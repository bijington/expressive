using Expressive.Typed;
using System;
using System.Globalization;
using System.Linq;

namespace Expressive.Playground;

internal readonly record struct Variable(string Name, string Type, string Text)
{
    internal static readonly string[] Types = ["Decimal", "Int", "Long", "Double", "Bool", "String", "Date", "Null"];

    internal static Variable[] Example() =>
    [
        new("Price", "Decimal", "10"),
        new("Quantity", "Int", "3"),
        new("Discounted", "Bool", "true"),
        new("Ordered", "Date", "2024-02-28")
    ];

    internal ExpressiveValue Read()
    {
        var culture = CultureInfo.CurrentCulture;
        return Type switch
        {
            "Decimal" when decimal.TryParse(Text, NumberStyles.Float, culture, out var amount) => amount,
            "Int" when int.TryParse(Text, out var count) => count,
            "Long" when long.TryParse(Text, out var number) => number,
            "Double" when double.TryParse(Text, NumberStyles.Float, culture, out var value) => value,
            "Bool" when bool.TryParse(Text, out var flag) => flag,
            "String" => Text,
            "Date" when DateTime.TryParseExact(Text, ["yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) => date,
            "Null" => default,
            _ => throw new FormatException($"[{Name}] needs a valid {Type} value.")
        };
    }
}

internal sealed class FormulaSession(Context context)
{
    private readonly Dictionary<string, ExpressiveValue> values = new(StringComparer.Ordinal);
    private string? source;
    private Expression<ExpressiveValue>? expression;

    internal string Evaluate(string formula, IEnumerable<Variable> inputs)
    {
        if (string.IsNullOrWhiteSpace(formula))
        {
            throw new FormatException("Enter an expression.");
        }

        this.values.Clear();
        foreach (var item in inputs)
        {
            var name = item.Name.Trim();
            if (name.Length == 0 || name.Contains('[') || name.Contains(']') || name.Contains('\\'))
            {
                throw new FormatException("Enter a variable name without brackets or backslashes.");
            }
            if (!this.values.TryAdd(name, item.Read()))
            {
                throw new FormatException($"Duplicate variable [{name}].");
            }
        }

        if (this.expression == null || this.source != formula)
        {
            this.expression = new Expression<ExpressiveValue>(formula, context);
            this.source = formula;
        }
        var result = this.expression.Evaluate(this.values);
        var names = this.expression.ReferencedVariables;
        var variables = names.Count == 0 ? "none" : string.Join(", ", names.OrderBy(name => name));
        return $"{Describe(result)}\nReferenced variables: {variables}";
    }

    private static string Describe(ExpressiveValue result)
    {
        if (result.IsNull)
        {
            return "null";
        }
        if (result.TryGet(out decimal amount))
        {
            return $"{amount} (decimal)";
        }
        if (result.TryGet(out int count))
        {
            return $"{count} (int)";
        }
        if (result.TryGet(out long number))
        {
            return $"{number} (long)";
        }
        if (result.TryGet(out double value))
        {
            return $"{value} (double)";
        }
        if (result.TryGet(out bool flag))
        {
            return $"{flag} (bool)";
        }
        if (result.TryGet(out string text))
        {
            return $"{text} (string)";
        }
        if (result.TryGet(out DateTime date))
        {
            return $"{date:O} (DateTime)";
        }
        return "Unsupported result type";
    }
}
