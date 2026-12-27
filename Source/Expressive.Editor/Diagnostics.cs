namespace Expressive.Editor;

public sealed record Issue(int Start, int Length, string Message, bool Incomplete = false);

public sealed partial class FormulaLanguage
{
    private IReadOnlyList<Issue> Diagnose(string text, IReadOnlyList<Fragment> parts)
    {
        var issues = new List<Issue>();
        var stack = new Stack<(int Index, int Commas)>();
        for (int i = 0; i < parts.Count; i++)
        {
            var p = parts[i];
            var token = text[p.Start..p.End];
            if (!p.Complete)
            {
                issues.Add(new(p.Start, p.Length, $"Finish the {p.Kind.ToString().ToLowerInvariant()}.", true));
            }
            else if (p.Kind == TokenKind.Variable && !this.variables.Contains(VariableName.Decode(token)))
            {
                issues.Add(new(p.Start, p.Length, $"Unknown variable {token}."));
            }
            else if (p.Kind == TokenKind.Unknown)
            {
                issues.Add(new(p.Start, p.Length, $"Unknown token {token}.", p.End == text.Length));
            }
            else if (token == "(")
            {
                stack.Push((i, 0));
            }
            else if (token == ",")
            {
                if (!stack.TryPop(out var frame))
                {
                    issues.Add(new(p.Start, 1, "Unexpected comma."));
                    continue;
                }
                if (i == frame.Index + 1 || text[parts[i - 1].Start] == ',')
                {
                    issues.Add(new(p.Start, 1, "Missing argument.", true));
                }
                stack.Push((frame.Index, frame.Commas + 1));
            }
            else if (token == ")")
            {
                if (!stack.TryPop(out var frame))
                {
                    issues.Add(new(p.Start, 1, "Unexpected closing parenthesis."));
                    continue;
                }
                if (text[parts[i - 1].Start] == ',')
                {
                    issues.Add(new(p.Start, 1, "Missing argument.", true));
                }
                if (frame.Index == 0 || parts[frame.Index - 1].Kind != TokenKind.Function)
                {
                    continue;
                }
                var function = parts[frame.Index - 1];
                var name = text[function.Start..function.End];
                int count = i == frame.Index + 1 ? 0 : frame.Commas + 1;
                if (this.overrides.Contains(name) || !Functions.TryGetValue(name, out var guide))
                {
                    continue;
                }
                var args = guide.Arguments;
                var minimum = args.Count(a => !a.Optional);
                var repeat = args.Length > 0 && args[^1].Repeatable;
                if (count < minimum || (!repeat && count > args.Length))
                {
                    var expected = repeat ? $"at least {minimum}" :
                        minimum == args.Length ? minimum.ToString() : $"{minimum} to {args.Length}";
                    var noun = expected == "1" ? "argument" : "arguments";
                    issues.Add(new(function.Start, function.Length, $"{name} expects {expected} {noun}, found {count}.", true));
                }
            }
        }

        foreach (var frame in stack)
        {
            issues.Add(new(parts[frame.Index].Start, 1, "Missing closing parenthesis.", true));
        }
        if (parts.Count > 0 && parts[^1].Kind == TokenKind.Operator)
        {
            issues.Add(new(parts[^1].Start, parts[^1].Length, "Enter the next operand.", true));
        }
        return issues;
    }
}
