namespace Expressive.Editor;

public enum TokenKind
{
    Variable, Function, Number, Literal, Operator, Punctuation, Unknown
}

/// <summary>Offsets are UTF-16 indices into the original input. Whitespace is omitted.</summary>
public readonly record struct Fragment(int Start, int Length, TokenKind Kind, bool Complete = true)
{
    public int End => Start + Length;
}

/// <summary>Snapshot of editor vocabulary. Recreate after changing a context's registrations.</summary>
public sealed partial class FormulaLanguage
{
    private readonly HashSet<string> functions;
    private readonly string[] operators;
    private readonly HashSet<string> variables;

    public FormulaLanguage(Context context, IEnumerable<string> variableNames)
        : this(context, variableNames, [])
    {
    }

    /// <summary>List built-in names replaced by custom callbacks to suppress their original documentation and arity checks.</summary>
    public FormulaLanguage(Context context, IEnumerable<string> variableNames, IEnumerable<string> overriddenFunctions)
    {
        this.overrides = overriddenFunctions.ToHashSet(StringComparer.Ordinal);
        this.functions = context.RegisteredFunctions.Select(f => f.Name).ToHashSet(StringComparer.Ordinal);
        this.operators = context.RegisteredOperators.SelectMany(op => op.Tags)
            .Where(tag => !string.IsNullOrEmpty(tag)).Distinct().OrderByDescending(tag => tag.Length).ToArray();
        Help = CreateHelp(context);
        this.variables = variableNames.ToHashSet(StringComparer.Ordinal);
    }

    public IReadOnlyList<Fragment> Scan(string text)
    {
        var parts = new List<Fragment>();
        int i = 0;
        while (i < text.Length)
        {
            int start = i;
            char c = text[i++];
            if (char.IsWhiteSpace(c))
            {
                continue;
            }
            var kind = TokenKind.Unknown;
            bool complete = true;
            if (c is '[' or '#' or '\'' or '"')
            {
                kind = c == '[' ? TokenKind.Variable : TokenKind.Literal;
                char close = c == '[' ? ']' : c;
                complete = false;
                while (i < text.Length)
                {
                    char next = text[i++];
                    if (next == close)
                    {
                        complete = true;
                        break;
                    }
                    if (next == '\\' && i < text.Length)
                    {
                        i++;
                    }
                }
            }
            else if (c is '(' or ')' or ',')
            {
                kind = TokenKind.Punctuation;
            }
            else if (char.IsDigit(c) || (c == '.' && i < text.Length && char.IsDigit(text[i])))
            {
                kind = TokenKind.Number;
                while (i < text.Length && char.IsDigit(text[i]))
                {
                    i++;
                }
                if (c != '.' && i < text.Length && text[i] == '.')
                {
                    i++;
                    while (i < text.Length && char.IsDigit(text[i]))
                    {
                        i++;
                    }
                }
                if (i < text.Length && text[i] is 'e' or 'E')
                {
                    i++;
                    if (i < text.Length && text[i] is '+' or '-' or '−')
                    {
                        i++;
                    }
                    complete = i < text.Length && char.IsDigit(text[i]);
                    while (i < text.Length && char.IsDigit(text[i]))
                    {
                        i++;
                    }
                }
            }
            else if (char.IsLetter(c) || c == '_')
            {
                while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '_'))
                {
                    i++;
                }
                var word = text[start..i];
                if (this.functions.Contains(word))
                {
                    kind = TokenKind.Function;
                }
                else if (this.operators.Contains(word))
                {
                    kind = TokenKind.Operator;
                }
                else if (word is "true" or "false" or "null" or "TRUE" or "FALSE" or "NULL")
                {
                    kind = TokenKind.Literal;
                }
            }
            else
            {
                foreach (var op in this.operators)
                {
                    if (text.AsSpan(start).StartsWith(op, StringComparison.Ordinal))
                    {
                        kind = TokenKind.Operator;
                        i = start + op.Length;
                        break;
                    }
                }
            }
            parts.Add(new Fragment(start, i - start, kind, complete));
        }
        return parts;
    }
}
