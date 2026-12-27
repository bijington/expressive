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
var operators = new Dictionary<string, (string Summary, string Example)>
{
    ["Plus"] = ("Adds numbers. As a prefix, keeps the sign of its operand.", "7 @ 3"),
    ["Subtract"] = ("Subtracts the right operand from the left. A leading sign negates its operand.", "7 @ 3"),
    ["Multiply"] = ("Multiplies two numbers.", "6 @ 7"),
    ["Divide"] = ("Divides the left operand by the right. Integer inputs can give a fractional result.", "5 @ 2"),
    ["Modulus"] = ("Returns the remainder of division. Compare with IEEERemainder for a different rounding rule.", "7 @ 2"),
    ["Equal"] = ("Tests for equality. IgnoreCaseForEquality enables case-insensitive text comparisons.", "'a' @ 'A'"),
    ["NotEqual"] = ("Tests whether two values differ.", "3 @ 4"),
    ["GreaterThan"] = ("Tests whether the left side is strictly larger.", "10 @ 9"),
    ["LessThan"] = ("Tests whether the left side is strictly smaller.", "2 @ 2"),
    ["GreaterThanOrEqual"] = ("Tests whether the left side meets or exceeds the threshold.", "10 @ 10"),
    ["LessThanOrEqual"] = ("Tests whether the left side stays within an inclusive upper limit.", "3 @ 3"),
    ["And"] = ("Requires both conditions to be true. A false left operand can skip the right operand.", "true @ false"),
    ["Or"] = ("Requires at least one true condition. A true left operand can skip the right operand.", "false @ true"),
    ["Not"] = ("Inverts the truth value of its operand.", "@ false"),
    ["BitwiseAnd"] = ("Keeps only bits set in both integers. Useful for testing a mask.", "6 @ 3"),
    ["BitwiseOr"] = ("Sets a bit when either integer has that bit set.", "6 @ 3"),
    ["BitwiseExclusiveOr"] = ("Bitwise XOR sets bits that differ between the two integers. Use Pow for exponentiation.", "6 @ 3"),
    ["LeftShift"] = ("Shifts the bits of an integer left by the specified count.", "3 @ 2"),
    ["RightShift"] = ("Shifts the bits of an integer right by the specified count.", "12 @ 2"),
    ["NullCoalescing"] = ("Uses the right operand as a fallback when the left operand is null.", "null @ 42"),
    ["ParenthesisOpen"] = ("Starts a group. The enclosed expression is evaluated as a unit.", "@2 + 3) * 4"),
    ["ParenthesisClose"] = ("Ends a group or function argument list. Match each closing parenthesis to an opening one.", "(2 + 3@ * 4")
};

// Operator pages still use the alias templates below during migration.
foreach (var entry in BuiltInDocumentation.Entries.Where(e => e.Implementation.EndsWith("Operator", StringComparison.Ordinal)))
{
    foreach (var example in entry.Examples)
    {
        Run(example);
    }
}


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
    var guide = operators[name];
    operators.Remove(name);
    var tags = op.Tags.Distinct().ToArray();
    var prefix = op.GetPrecedence(null);
    var rank = op.GetPrecedence(new Token("1", 0));
    var examples = tags.Select(tag => Run(guide.Example.Replace("@", tag))).ToList();
    if (prefix != rank)
    {
        examples.Add(Run(tags.First() + "5"));
    }
    pages.Add(new
    {
        name,
        kind = "Operator",
        category,
        path = $"Source/Expressive/Operators/{category}/{type.Name}.cs",
        tags,
        rank = (int)rank,
        prefix = (int)prefix,
        summary = guide.Summary,
        examples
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
