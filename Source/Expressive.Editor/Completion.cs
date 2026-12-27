namespace Expressive.Editor;

public sealed record Suggestion(string Label, string Insert, int Start, int End, int Caret);
public sealed record Assistance(IReadOnlyList<Fragment> Parts, IReadOnlyList<Suggestion> Suggestions, string? Signature, IReadOnlyList<Issue> Issues);

public sealed partial class FormulaLanguage
{
    // Context metadata exposes names only. Never invoke a function to infer its parameters.
    private static readonly Dictionary<string, string[]> Parameters = new()
    {
        ["If"] = ["condition", "whenTrue", "whenFalse"],
        ["Round"] = ["number", "digits"],
        ["Abs"] = ["number"],
        ["Length"] = ["text"],
        ["Contains"] = ["text", "value"],
        ["StartsWith"] = ["text", "prefix"],
        ["EndsWith"] = ["text", "suffix"],
        ["Substring"] = ["text", "start", "length"],
        ["AddDays"] = ["date", "days"]
    };

    public Assistance Assist(string text, int caret)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(caret);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(caret, text.Length);
        var parts = Scan(text);
        var current = parts.LastOrDefault(p => p.Start < caret);
        var issues = Diagnose(text, parts);
        var signature = Signature(text, parts, caret);
        int start = caret;
        int end = caret;
        bool variable = false;
        if (current.Length > 0 && current.End >= caret)
        {
            var first = text[current.Start];
            if (current.Kind == TokenKind.Variable && (!current.Complete || caret < current.End))
            {
                variable = true;
            }
            else if (current.Kind is TokenKind.Number or TokenKind.Literal or TokenKind.Variable || first == ')')
            {
                return new(parts, [], signature, issues);
            }
            else if (current.Kind == TokenKind.Operator && !char.IsLetter(first))
            {
                return new(parts, [], signature, issues);
            }
            else if (first != '(' && first != ',')
            {
                if (!char.IsLetter(first) && first != '_')
                {
                    return new(parts, [], signature, issues);
                }
            }

            if (variable || char.IsLetter(first) || first == '_')
            {
                start = current.Start;
                end = current.End;
            }
        }

        var prefix = text[start..caret];
        var suggestions = new List<Suggestion>();
        void Offer(string label, string insert, int offset = 0)
        {
            if (label.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                suggestions.Add(new(label, insert, start, end, start + insert.Length + offset));
            }
        }

        bool afterValue = current.End < caret && current.Length > 0 &&
            (current.Kind is TokenKind.Number or TokenKind.Variable or TokenKind.Literal || text[current.Start] == ')');
        if (!afterValue)
        {
            foreach (var name in this.variables)
            {
                Offer($"[{name}]", $"[{name}]");
            }
        }
        if (!variable && !afterValue)
        {
            bool hasParen = end < text.Length && text[end] == '(';
            foreach (var name in this.functions)
            {
                Offer(name + "()", hasParen ? name : name + "()", hasParen ? 1 : -1);
            }
            foreach (var literal in new[] { "true", "false", "null" })
            {
                Offer(literal, literal);
            }
        }
        if (!variable && (afterValue || prefix.Length > 0))
        {
            foreach (var tag in this.operators)
            {
                if (tag is not ("(" or ")" or ","))
                {
                    Offer(tag, tag);
                }
            }
        }
        return new(parts, suggestions, signature, issues);
    }

    private static string? Signature(string text, IReadOnlyList<Fragment> parts, int caret)
    {
        int depth = 0;
        int argument = 0;
        for (int i = parts.Count - 1; i >= 0; i--)
        {
            var part = parts[i];
            if (part.Start >= caret || part.Kind != TokenKind.Punctuation)
            {
                continue;
            }
            switch (text[part.Start])
            {
                case ')':
                    depth++;
                    break;
                case ',' when depth == 0:
                    argument++;
                    break;
                case '(' when depth > 0:
                    depth--;
                    break;
                case '(' when i > 0 && parts[i - 1].Kind == TokenKind.Function:
                    var name = text[parts[i - 1].Start..parts[i - 1].End];
                    if (Parameters.TryGetValue(name, out var names))
                    {
                        return $"{name}({string.Join(", ", names)}) · {names.ElementAtOrDefault(argument) ?? "extra argument"}";
                    }
                    return $"{name} · argument {argument + 1}";
            }
        }
        return null;
    }
}
