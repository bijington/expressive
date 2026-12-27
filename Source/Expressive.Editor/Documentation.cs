using Expressive.Documentation;

namespace Expressive.Editor;

/// <summary>Help for a completion label or an operator tag.</summary>
public sealed record EditorHelp(string Syntax, string Summary, string Returns, string Remarks);

public sealed partial class FormulaLanguage
{
    private readonly HashSet<string> overrides;

    private static readonly Dictionary<string, BuiltIn> Functions = BuiltInDocumentation.Entries
        .Where(entry => entry.Implementation.EndsWith("Function", StringComparison.Ordinal))
        .ToDictionary(entry => entry.Implementation[..^"Function".Length], StringComparer.Ordinal);

    private static readonly Dictionary<string, BuiltIn> Operators = BuiltInDocumentation.Entries
        .Where(entry => entry.Implementation.EndsWith("Operator", StringComparison.Ordinal))
        .ToDictionary(entry => entry.Implementation, StringComparer.Ordinal);

    /// <summary>Look up a suggestion by Label or an operator by any registered alias.</summary>
    public IReadOnlyDictionary<string, EditorHelp> Help
    {
        get;
    }

    private static EditorHelp Describe(BuiltIn entry) =>
        new(entry.Syntax, entry.Summary, entry.Returns, entry.Remarks);

    private IReadOnlyDictionary<string, EditorHelp> CreateHelp(Context context)
    {
        var help = new Dictionary<string, EditorHelp>(StringComparer.Ordinal);
        foreach (var name in this.functions)
        {
            if (!this.overrides.Contains(name) && Functions.TryGetValue(name, out var guide))
            {
                help.Add(name + "()", Describe(guide));
            }
        }

        foreach (var op in context.RegisteredOperators)
        {
            if (Operators.TryGetValue(op.GetType().Name, out var guide))
            {
                var description = Describe(guide);
                foreach (var tag in op.Tags)
                {
                    help[tag] = description;
                }
            }
        }
        return help;
    }
}
