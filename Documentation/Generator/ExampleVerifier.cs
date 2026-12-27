using System;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace Expressive.Documentation;

internal static class ExampleVerifier
{
    internal static (string Display, string Type) Verify(Example example, object? result)
    {
        var type = result?.GetType().Name ?? "null";
        var display = result switch
        {
            DateTime date => date.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture),
            string text => JsonSerializer.Serialize(text),
            null => "null",
            _ => Convert.ToString(result, CultureInfo.InvariantCulture) ?? "null"
        };
        if (type != example.ExpectedType ||
            (display != example.ExpectedValue && !WithinRoundingError(example.ExpectedValue, result)))
        {
            throw new InvalidDataException(
                $"{example.Formula}: expected {example.ExpectedValue} ({example.ExpectedType}), got {display} ({type}).");
        }
        return (display, type);
    }

    // Platform math libraries can round transcendental functions differently.
    private static bool WithinRoundingError(string expected, object? result)
    {
        if (result is not double actual || !double.IsFinite(actual) ||
            !double.TryParse(expected, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ||
            !double.IsFinite(value))
        {
            return false;
        }
        return actual >= Math.BitDecrement(Math.BitDecrement(value)) &&
            actual <= Math.BitIncrement(Math.BitIncrement(value));
    }
}
