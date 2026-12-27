namespace Expressive.Editor;

public sealed record Suggestion(string Label, string Insert, int Start, int End, int Caret);
public sealed record Assistance(IReadOnlyList<Fragment> Parts, IReadOnlyList<Suggestion> Suggestions, string? Signature, IReadOnlyList<Issue> Issues)
{
    public string? ParameterHelp
    {
        get; init;
    }
}

public sealed partial class FormulaLanguage
{
    public Assistance Assist(string text, int caret)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(caret);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(caret, text.Length);
        var parts = Scan(text);
        var current = parts.LastOrDefault(p => p.Start < caret);
        var issues = Diagnose(text, parts);
        var signature = Signature(text, parts, caret, out var detail);
        Assistance Result(IReadOnlyList<Suggestion> items) => new(parts, items, signature, issues)
        {
            ParameterHelp = detail
        };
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
                return Result([]);
            }
            else if (current.Kind == TokenKind.Operator && !char.IsLetter(first))
            {
                return Result([]);
            }
            else if (first != '(' && first != ',')
            {
                if (!char.IsLetter(first) && first != '_')
                {
                    return Result([]);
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
                var escaped = name.Replace(@"\", @"\\").Replace("[", @"\[").Replace("]", @"\]");
                var token = $"[{escaped}]";
                Offer(token, token);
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
        return Result(suggestions);
    }

    private string? Signature(string text, IReadOnlyList<Fragment> parts, int caret, out string? detail)
    {
        detail = null;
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
                    if (this.overrides.Contains(name) || !Functions.TryGetValue(name, out var guide))
                    {
                        return $"{name} · argument {argument + 1}";
                    }

                    var args = guide.Arguments;
                    if (args.Length == 0)
                    {
                        detail = guide.Summary;
                        return guide.Syntax;
                    }
                    if (argument >= args.Length && !args[^1].Repeatable)
                    {
                        return $"{guide.Syntax} · extra argument";
                    }
                    var parameter = args[Math.Min(argument, args.Length - 1)];
                    var qualifier = parameter.Optional ? ", optional" : parameter.Repeatable ? ", repeatable" : "";
                    detail = $"{parameter.Type}{qualifier} · {parameter.Description}";
                    return $"{guide.Syntax} · {parameter.Name}";
            }
        }
        return null;
    }
}
