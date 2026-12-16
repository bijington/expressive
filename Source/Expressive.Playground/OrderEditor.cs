using Expressive.Typed;
using System;
using System.Globalization;
using System.Linq;

namespace Expressive.Playground;

internal static partial class PlaygroundChecks
{
    internal sealed class Session
    {
        private string? source;
        private Expression<Order, ExpressiveValue>? expression;

        internal string Evaluate(string formula, string price, string quantity, bool discounted)
        {
            if (string.IsNullOrWhiteSpace(formula))
            {
                throw new FormatException("Enter an expression.");
            }

            if (!decimal.TryParse(price, NumberStyles.Float, CultureInfo.CurrentCulture, out var unitPrice))
            {
                throw new FormatException("Enter a valid unit price.");
            }

            if (!int.TryParse(quantity, out var count))
            {
                throw new FormatException("Enter a whole number for quantity.");
            }

            if (this.expression == null || this.source != formula)
            {
                this.expression = new Expression<Order, ExpressiveValue>(formula);
                this.source = formula;
            }
            var result = this.expression.Evaluate(new Order(unitPrice, count, discounted));
            var names = this.expression.ReferencedVariables;
            var variables = names.Count == 0 ? "none" : string.Join(", ", names.OrderBy(name => name));
            return $"{Describe(result)}\nReferenced variables: {variables}";
        }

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
