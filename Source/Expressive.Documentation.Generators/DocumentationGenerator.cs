using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using System.Xml.Linq;

namespace Expressive.Documentation.Generators;

[Generator(LanguageNames.CSharp)]
public sealed class DocumentationGenerator : IIncrementalGenerator
{
    private static readonly DiagnosticDescriptor Invalid = new("EXPDOC001", "Invalid built-in documentation",
        "{0}: {1}", "Expressive", DiagnosticSeverity.Error, true);
    private static readonly DiagnosticDescriptor Duplicate = new("EXPDOC002", "Duplicate documented implementation",
        "Multiple entries for '{0}'", "Expressive", DiagnosticSeverity.Error, true);

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var entries = context.AdditionalTextsProvider
            .Where(file => file.Path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
            .SelectMany((file, token) => Read(file, token));
        context.RegisterSourceOutput(entries.Collect(), Emit);
    }

    private static ImmutableArray<Entry> Read(AdditionalText file, CancellationToken token)
    {
        var source = file.GetText(token);
        if (source == null)
        {
            return ImmutableArray<Entry>.Empty;
        }

        var entries = ImmutableArray.CreateBuilder<Entry>();
        var root = CSharpSyntaxTree.ParseText(source, path: file.Path, cancellationToken: token).GetRoot(token);
        foreach (var declaration in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
        {
            var name = declaration.Identifier.ValueText;
            if (!name.EndsWith("Function", StringComparison.Ordinal) && !name.EndsWith("Operator", StringComparison.Ordinal))
            {
                continue;
            }

            var trivia = declaration.GetLeadingTrivia().LastOrDefault(t => t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia));
            var comment = trivia.ToFullString();
            // Ignore unrelated class comments. The Pages build checks coverage against the registry.
            if (!comment.Contains("<syntax") && !comment.Contains("<argument"))
            {
                continue;
            }

            var location = Location.Create(file.Path, trivia.FullSpan, source.Lines.GetLinePositionSpan(trivia.FullSpan));
            try
            {
                var xml = Regex.Replace(comment, @"(?m)^[ \t]*///", "");
                var doc = XElement.Parse("<member>" + xml + "</member>");
                entries.Add(new Entry(name, location, Build(name, doc), null));
            }
            catch (Exception error) when (error is XmlException || error is FormatException)
            {
                entries.Add(new Entry(name, location, "", error.Message));
            }
        }
        return entries.ToImmutable();
    }

    private static string Required(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new FormatException($"Missing or empty {field}");
        }
        return value!.Trim();
    }

    private static string Literal(string text) => SymbolDisplay.FormatLiteral(text, true);

    private static string Build(string name, XElement doc)
    {
        string Text(string tag)
        {
            if (doc.Elements(tag).Skip(1).Any())
            {
                throw new FormatException($"Duplicate <{tag}>");
            }
            return Required(doc.Element(tag)?.Value, $"<{tag}>");
        }
        bool function = name.EndsWith("Function", StringComparison.Ordinal);
        var syntax = Text("syntax");
        var arguments = new List<string>();
        var labels = new List<string>();
        var names = new HashSet<string>(StringComparer.Ordinal);
        bool optional = false;
        bool repeat = false;
        foreach (var argument in doc.Elements("argument"))
        {
            var label = Required(argument.Attribute("name")?.Value, "argument name");
            if (!Regex.IsMatch(label, @"^[A-Za-z_]\w*$"))
            {
                throw new FormatException($"Invalid argument name '{label}'");
            }
            var type = Required(argument.Attribute("type")?.Value, $"type for '{label}'");
            var help = Required(argument.Value, $"description for '{label}'");
            if (!names.Add(label))
            {
                throw new FormatException($"Duplicate argument '{label}'");
            }
            bool nextOptional = (bool?)argument.Attribute("optional") ?? false;
            if (!function && (nextOptional || argument.Attribute("repeatable") != null))
            {
                throw new FormatException("Operator operands cannot be optional or repeatable");
            }
            if (repeat || (optional && !nextOptional))
            {
                throw new FormatException("Optional arguments must follow required ones and a repeatable argument must be last");
            }
            optional = nextOptional;
            repeat = (bool?)argument.Attribute("repeatable") ?? false;
            labels.Add(optional ? $"[{label}]" : label);
            arguments.Add($"new({Literal(label)}, {Literal(type)}, {Literal(help)}, {(optional ? "true" : "false")}, {(repeat ? "true" : "false")})");
        }

        if (function)
        {
            if (repeat)
            {
                labels.Add("...");
            }
            var expected = name.Substring(0, name.Length - "Function".Length) + "(" + string.Join(", ", labels) + ")";
            if (syntax != expected)
            {
                throw new FormatException($"Expected <syntax>{expected}</syntax> from the declared arguments");
            }
        }
        else
        {
            // Expressive operators have a single tag with either one or two operands.
            var parts = syntax.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var valid = parts.Length switch
            {
                1 => labels.Count == 0,
                2 => labels.Count == 1 && parts[1] == labels[0],
                3 => labels.Count == 2 && parts[0] == labels[0] && parts[2] == labels[1],
                _ => false
            };
            if (!valid)
            {
                throw new FormatException("Operator operands must appear in syntax order");
            }
        }

        var examples = doc.Elements("example").Select(example =>
        {
            if (example.Elements("code").Count() != 1 || example.Elements("expected").Count() != 1)
            {
                throw new FormatException("Each example requires exactly one <code> and one <expected>.");
            }
            var formula = Required(example.Element("code")?.Value, "example code");
            var expected = example.Element("expected")!;
            var type = Required(expected.Attribute("type")?.Value, "expected type");
            var value = Required(expected.Value, "expected value");
            return $"new({Literal(formula)}, {Literal(type)}, {Literal(value)})";
        }).ToArray();
        if (examples.Length == 0)
        {
            throw new FormatException("Provide at least one <example><code>");
        }
        var links = doc.Elements("seealso").Select(e => Literal(Required(e.Attribute("cref")?.Value, "seealso cref")));
        return $$"""
            new({{Literal(name)}}, {{Literal(Text("summary"))}}, {{Literal(syntax)}},
                new Argument[] { {{string.Join(", ", arguments)}} },
                {{Literal(Text("returns"))}}, {{Literal(doc.Element("remarks")?.Value.Trim() ?? "")}},
                new Example[] { {{string.Join(", ", examples)}} }, new string[] { {{string.Join(", ", links)}} })
            """;
    }

    private static void Emit(SourceProductionContext context, ImmutableArray<Entry> entries)
    {
        var items = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var entry in entries)
        {
            if (entry.Error != null)
            {
                context.ReportDiagnostic(Diagnostic.Create(Invalid, entry.Location, entry.Name, entry.Error));
            }
            else if (items.ContainsKey(entry.Name))
            {
                context.ReportDiagnostic(Diagnostic.Create(Duplicate, entry.Location, entry.Name));
            }
            else
            {
                items.Add(entry.Name, entry.Code);
            }
        }
        context.AddSource("BuiltInDocumentation.g.cs", SourceText.From($$"""
            // <auto-generated/>
            namespace Expressive.Documentation;
            internal sealed record Argument(string Name, string Type, string Description, bool Optional, bool Repeatable);
            internal sealed record Example(string Formula, string ExpectedType, string ExpectedValue);
            internal sealed record BuiltIn(string Implementation, string Summary, string Syntax, Argument[] Arguments,
                string Returns, string Remarks, Example[] Examples, string[] SeeAlso);
            internal static class BuiltInDocumentation
            {
                internal static readonly BuiltIn[] Entries = new BuiltIn[]
                {
                    {{string.Join(",\n        ", items.Values)}}
                };
            }
            """, Encoding.UTF8));
    }

    private sealed class Entry
    {
        internal readonly string Name;
        internal readonly Location Location;
        internal readonly string Code;
        internal readonly string? Error;

        internal Entry(string name, Location location, string code, string? error)
        {
            Name = name;
            Location = location;
            Code = code;
            Error = error;
        }
    }
}
