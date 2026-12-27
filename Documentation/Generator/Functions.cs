internal record Guide(string Parameters, string Summary, string Arguments, string Note = "");

internal static class Functions
{
    internal static Dictionary<string, Guide> Describe()
    {
        var guides = new Dictionary<string, Guide>(StringComparer.Ordinal)
        {
            ["Date"] = new("value, [format]", "Parses a date. Supply an exact .NET date format for text with a known layout.", "'31/01/2025', 'dd/MM/yyyy'", "Without a format the context culture determines how ambiguous dates are interpreted."),
            ["Decimal"] = new("value", "Converts a value to a base-10 decimal for calculations such as prices.", "'19.95'", "Number parsing uses the context culture. Null stays null."),
            ["Double"] = new("value", "Converts a value to a double-precision floating-point number.", "'2.5'", "Use Decimal for decimal arithmetic when binary rounding matters."),
            ["Integer"] = new("value", "Converts a value to a signed 32-bit integer.", "'42'", "For values outside the Int32 range, try Long. Use Truncate first to discard a fractional part."),
            ["Long"] = new("value", "Converts a value to a signed 64-bit integer.", "'3000000000'"),
            ["String"] = new("value, [format]", "Formats a value as text with an optional .NET format string.", "42, 'D4'", "Use a date format such as yyyy-MM-dd for dates. A null input stays null."),
            ["If"] = new("condition, whenTrue, whenFalse", "Evaluates the condition and returns the selected branch.", "false, [Missing], 42", "Only the chosen branch runs. A variable in the other branch can be absent at evaluation time. Both branches still need valid syntax."),
            ["In"] = new("value, candidate, ...", "Tests whether a value matches any of the candidates.", "'green', 'red', 'green', 'blue'", "Evaluation stops on the first match."),
            ["Abs"] = new("number", "Returns the magnitude of a number without its sign.", "-12"),
            ["Ceiling"] = new("number", "Rounds toward positive infinity.", "-2.7", "For negative numbers this moves toward zero."),
            ["Floor"] = new("number", "Rounds toward negative infinity.", "-2.7", "Compare with Truncate, which moves toward zero."),
            ["Truncate"] = new("number", "Discards the fractional part without rounding away from zero.", "-2.7"),
            ["Round"] = new("number, digits", "Rounds a number to the specified number of decimal places.", "2.5, 0", "Both arguments are required. Midpoint ties in this function go to the even neighbour."),
            ["Sign"] = new("number", "Returns −1 for negative numbers, 0 for zero and 1 for positive numbers.", "-0.5"),
            ["E"] = new("", "Returns Euler’s number, the base of the natural logarithm.", "", "Call E with empty parentheses. Use Log(value, E()) for the natural logarithm."),
            ["PI"] = new("", "Returns the ratio of a circle’s circumference to its diameter.", "", "Multiply degrees by PI() and divide by 180 to obtain radians."),
            ["Exp"] = new("power", "Raises Euler’s number to the supplied power.", "2"),
            ["Log"] = new("number, base", "Returns the logarithm in the given base.", "8, 2", "For a real finite result use a positive number and a positive base other than 1."),
            ["Log10"] = new("number", "Returns the base-10 logarithm.", "1000"),
            ["Pow"] = new("base, exponent", "Raises the base to a power.", "2, 8", "The ^ operator performs bitwise XOR. Use Pow for exponentiation."),
            ["Sqrt"] = new("number", "Returns the nonnegative square root.", "81", "A negative input produces NaN."),
            ["IEEERemainder"] = new("dividend, divisor", "Subtracts the divisor multiplied by the nearest integer quotient, resolving ties to even.", "7, 2", "This can differ from the % operator. Compare 7 % 2."),
            ["Random"] = new("minimum, maximum", "Generates a random number between two bounds.", "1, 2", "For Int32 bounds the minimum is inclusive and the maximum exclusive. Try Random(1, 7) for a die roll. Unsuitable for security-sensitive use."),
            ["Sum"] = new("value, ...", "Adds the supplied values. A collection input contributes its elements.", "10, 20, 30"),
            ["Count"] = new("value, ...", "Counts each scalar once and each collection by its item count.", "1, 1, 2", "Repeated values are counted separately."),
            ["Average"] = new("value, ...", "Returns the arithmetic mean using the same calculation as Mean.", "2, 4, 9"),
            ["Mean"] = new("value, ...", "Divides the sum of the values by their count.", "1, 2, 6", "Use Median when a few extreme observations would dominate the mean."),
            ["Median"] = new("value, ...", "Returns the middle of the sorted values.", "9, 1, 4", "For an even number of observations the two middle values are averaged."),
            ["Mode"] = new("value, ...", "Returns the most frequent value.", "3, 2, 2, 3", "When frequencies tie, the first value encountered wins."),
            ["Min"] = new("value, ...", "Returns the smallest of the supplied values.", "4, -2, 8"),
            ["Max"] = new("value, ...", "Returns the largest of the supplied values.", "4, -2, 8"),
            ["Concat"] = new("value, ...", "Joins values as text in argument order.", "'Order ', 42", "Insert literal separators as separate arguments."),
            ["Contains"] = new("text, value", "Checks whether text contains the search value.", "'reading between the lines', 'the'", "The context’s equality comparison controls case matching."),
            ["StartsWith"] = new("text, prefix", "Tests the start of a string.", "'invoice-42', 'invoice-'"),
            ["EndsWith"] = new("text, suffix", "Tests the end of a string.", "'report.csv', '.csv'"),
            ["Length"] = new("text", "Counts the UTF-16 code units in a string.", "'hello'"),
            ["Substring"] = new("text, start, length", "Extracts length characters from a zero-based start index.", "'abcdef', 2, 3", "Keep start and length nonnegative and their sum within the text length."),
            ["IndexOf"] = new("text, value, [start]", "Finds the first match at or after an optional zero-based starting position.", "'banana', 'na', 3", "The returned position is relative to the original text. No match returns −1."),
            ["Regex"] = new("text, pattern", "Tests whether a .NET regular expression matches the input.", "'AB42', '^[A-Z]{2}[0-9]+$'", "Use ^ and $ to match a whole line rather than a substring."),
            ["PadLeft"] = new("text, width, character", "Adds padding before the text to reach a total width.", "'42', 5, '0'", "Width includes the original text. Shorter widths leave it unchanged."),
            ["PadRight"] = new("text, width, character", "Adds padding after the text to reach a total width.", "'AB', 5, '.'")
        };

        foreach (var (name, label) in new[] { ("Sin", "sine"), ("Cos", "cosine"), ("Tan", "tangent") })
        {
            guides[name] = new("radians", $"Returns the {label} of an angle measured in radians.", "PI() / 4");
            guides["A" + name.ToLowerInvariant()] = new("ratio", $"Returns the inverse {label} in radians.", "0.5",
                name == "Tan" ? "The result lies between −π/2 and π/2." : "The ratio must be between −1 and 1 inclusive for a real result.");
        }

        foreach (var unit in new[] { "Year", "Month", "Day", "Hour", "Minute", "Second", "Millisecond" })
        {
            var word = unit.ToLowerInvariant();
            guides["Add" + unit + "s"] = new($"date, {word}s", $"Moves a date by the given number of {word}s.", "#2024-02-28 12:30:15#, 2",
                "Pass a negative amount to move backwards. Null inputs return null.");
            guides[unit + "Of"] = new("date", $"Extracts the {word} component of a date and time.", "#2024-02-28 12:30:15.123#",
                "This returns one calendar or clock component. It does not measure elapsed time.");
            if (unit is not ("Month" or "Year"))
            {
                guides[unit + "sBetween"] = new("start, end", $"Measures the elapsed time from start to end in total {word}s.",
                    "#2024-02-28 12:00:00#, #2024-02-29 18:30:00#", "The result can contain a fraction. Reversing the dates changes the sign.");
            }
        }
        return guides;
    }
}
