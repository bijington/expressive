using Expressive;
using Expressive.Documentation;
using Expressive.Operators;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var context = new Context(ExpressiveOptions.None);
var functions = BuiltInDocumentation.Entries
    .Where(entry => entry.Implementation.EndsWith("Function", StringComparison.Ordinal))
    .ToDictionary(entry => entry.Implementation[..^"Function".Length], StringComparer.Ordinal);
var operators = BuiltInDocumentation.Entries
    .Where(entry => entry.Implementation.EndsWith("Operator", StringComparison.Ordinal))
    .ToDictionary(entry => entry.Implementation[..^"Operator".Length], StringComparer.Ordinal);

var pages = new List<object>();
foreach (var function in context.RegisteredFunctions.OrderBy(f => f.Name))
{
    var name = function.Name;
    if (!functions.Remove(name, out var guide))
    {
        throw new InvalidDataException($"Missing XML documentation for {name}Function");
    }
    var path = Directory.GetFiles("Source/Expressive/Functions", name + "Function.cs", SearchOption.AllDirectories).Single();
    var count = Regex.Match(File.ReadAllText(path), @"ValidateParameterCount\(parameters,\s*(-?\d+),\s*(\d+)\)");
    if (!count.Success)
    {
        throw new InvalidDataException($"Review argument validation in {path}");
    }
    var exact = int.Parse(count.Groups[1].Value);
    var minimum = int.Parse(count.Groups[2].Value);
    var required = guide.Arguments.Count(a => !a.Optional);
    var variableCount = guide.Arguments.Any(a => a.Optional || a.Repeatable);
    if (required != minimum || variableCount != (exact == -1) || (exact >= 0 && guide.Arguments.Length != exact))
    {
        throw new InvalidDataException($"Review the documented signature of {name}");
    }
    pages.Add(new
    {
        name,
        kind = "Function",
        category = Directory.GetParent(path)!.Name,
        path,
        signature = guide.Syntax,
        arguments = guide.Arguments,
        returns = guide.Returns,
        seeAlso = guide.SeeAlso,
        arity = exact == -1 ? $"At least {minimum}" : $"Exactly {exact}",
        summary = guide.Summary,
        note = guide.Remarks,
        examples = guide.Examples.Select(Run).ToArray()
    });
}

foreach (var op in context.RegisteredOperators.Cast<IOperator>().OrderBy(o => o.GetType().Name))
{
    var type = op.GetType();
    var name = type.Name[..^"Operator".Length];
    var category = type.Namespace!.Split('.').Last();
    if (!operators.Remove(name, out var guide))
    {
        throw new InvalidDataException($"Missing XML documentation for {type.Name}");
    }
    var tags = op.Tags.Distinct().ToArray();
    var symbol = guide.Syntax.Split(' ', StringSplitOptions.RemoveEmptyEntries)[guide.Arguments.Length == 2 ? 1 : 0];
    if (!tags.Contains(symbol))
    {
        throw new InvalidDataException($"Unregistered symbol '{symbol}' in the syntax for {type.Name}");
    }
    var prefix = op.GetPrecedence(null);
    var rank = op.GetPrecedence(new Token("1", 0));
    pages.Add(new
    {
        name,
        kind = "Operator",
        category,
        path = $"Source/Expressive/Operators/{category}/{type.Name}.cs",
        tags,
        rank = (int)rank,
        prefix = (int)prefix,
        signature = guide.Syntax,
        arguments = guide.Arguments,
        returns = guide.Returns,
        seeAlso = guide.SeeAlso,
        summary = guide.Summary,
        note = guide.Remarks,
        examples = guide.Examples.Select(Run).ToArray()
    });
}
if (functions.Count + operators.Count != 0)
{
    throw new InvalidDataException("Unregistered documentation entries: " + string.Join(", ", functions.Keys.Concat(operators.Keys)));
}
File.WriteAllText(args.Single(), JsonSerializer.Serialize(pages, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Verified {pages.Count} registered entries.");

object Run(string formula)
{
    try
    {
        var result = new Expression(formula, context).Evaluate();
        var display = result switch
        {
            DateTime date => date.ToString("yyyy-MM-dd HH:mm:ss.fff"),
            string text => JsonSerializer.Serialize(text),
            _ => result?.ToString() ?? "null"
        };
        return new
        {
            formula,
            display,
            type = result?.GetType().Name ?? "null"
        };
    }
    catch (Exception error)
    {
        throw new InvalidDataException($"Example failed: {formula}", error);
    }
}
