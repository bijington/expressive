using Expressive.Editor;
using Expressive.Exceptions;
using Expressive.Operators;
using Expressive.Typed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Expressive.Playground
{
    // Both the MAUI app and the headless target run this code.
    internal static partial class PlaygroundChecks
    {
        internal const string Total = "If([Discounted], [Price] * 0.9, [Price]) * [Quantity]";

        [ExpressiveModel]
        private readonly partial record struct Order(
            [property: ExpressiveName("Price")] decimal UnitPrice, int Quantity, bool Discounted)
        {
            public DateTime Ordered => new DateTime(2024, 2, 28);

            [ExpressiveIgnore]
            public DateTime Created => throw new InvalidOperationException("Ignored property was read.");
        }

        internal static string Run()
        {
            var language = new FormulaLanguage(new Context(ExpressiveOptions.None), new[] { "Price" });
            var edit = JsonSerializer.Deserialize("""{"Id":1,"Text":"If([Pri","Caret":7}""", EditorJson.Default.Edit)!;
            var help = language.Assist(edit.Text, edit.Caret);
            var payload = JsonSerializer.Serialize(new Highlight(edit.Id, help), EditorJson.Default.Highlight);
            Check(payload.Contains("[Price]") && payload.Contains("Variable") && help.Issues.Count == 2, "Editor bridge");
            var catalogue = JsonSerializer.Serialize(language.Help, EditorJson.Default.Help);
            Check(catalogue.Contains("Pow(base, exponent)") && language.Help["×"] == language.Help["*"], "Generated tooltips");
            var power = language.Assist("Pow(2, ", 7);
            Check(power.ParameterHelp?.Contains("power") == true, "Generated parameter help");
            var session = new FormulaSession(new Context(ExpressiveOptions.None));
            var sample = Variable.Example();
            Check(session.Evaluate(Total, sample).StartsWith("27", StringComparison.Ordinal), "Editor total");
            sample[1] = new("Quantity", "Int", "4");
            sample[2] = new("Discounted", "Bool", "false");
            Check(session.Evaluate(Total, sample).StartsWith("40", StringComparison.Ordinal), "Editor reuse");
            Check(session.Evaluate("[Quantity] > 0", sample).StartsWith("True", StringComparison.Ordinal), "Editor boolean");
            Check(session.Evaluate("[Fee] + [Price]", [.. sample, new("Fee", "Decimal", "7")]).StartsWith("17", StringComparison.Ordinal), "Extra variable");
            Check(session.Evaluate("[Note]", [new("Note", "Null", "")]).StartsWith("null", StringComparison.Ordinal), "Editor null");
            Check(session.Evaluate("[Greeting]", [new("Greeting", "String", "Hello")]).StartsWith("Hello", StringComparison.Ordinal), "Editor string");
            Check(session.Evaluate("1+2", []).StartsWith("3", StringComparison.Ordinal), "No variables");
            try
            {
                session.Evaluate("[Price]", [.. sample, sample[0]]);
                throw new InvalidOperationException("Accepted duplicate name");
            }
            catch (FormatException)
            {
                // Expected for duplicate variables.
            }
            var total = new Expression<Order, decimal>(Total);
            var order = new Order(10m, 3, true);
            Check(total.Evaluate(order) == 27m, "Discounted model total");
            order = order with
            {
                Discounted = false,
                Quantity = 4
            };
            Check(total.Evaluate(order) == 40m, "Updated model total");

            Check(new Expression<Order, int>("DayOf(AddDays([Ordered], 1))").Evaluate(order) == 29, "Generated date");
            Check(new Expression<decimal>("Median(1, Mode(4, 4, 3), 9)").Evaluate() == 4m, "Typed statistics");
            Check(new Expression<int>("IndexOf('abc', 'b')").Evaluate() == 1, "String lookup");

            var context = new Context(ExpressiveOptions.None);
            context.RegisterTypedFunction("Choose", args =>
            {
                args.RequireCount(3);
                return args.Evaluate(args.Evaluate<bool>(0) ? 1 : 2);
            });
            context.RegisterTypedOperator("**", OperatorPrecedence.Multiply,
                args => args.Evaluate<decimal>(0) * args.Evaluate<int>(1));
            Check(context.RegisteredFunctions.Any(f => f.Name == "Choose"), "Function metadata");
            Check(context.RegisteredOperators.Any(op => op.Tags.Contains("**")), "Operator metadata");
            var selected = new Expression<Order, decimal>("Choose([Discounted], [Missing], [Price] ** [Quantity])", context);
            Check(selected.Evaluate(order) == 40m, "Lazy typed function with a custom operator");

            var variables = new Dictionary<string, ExpressiveValue>
            {
                { "Price", 10m }, { "Discounted", true }, { "Quantity", 3 }
            };
            Check(new Expression<decimal>(Total).Evaluate(variables) == 27m, "Dictionary total");
            Check(new Expression<Order, bool>("[Quantity] > 0 || [Missing]").Evaluate(order), "Short circuit");
            Check(new Expression<ExpressiveValue>("5/2").Evaluate().Get<double>() == 2.5, "Division");
            Check(new Expression<long>("[n]+1").Evaluate(new Dictionary<string, ExpressiveValue> { { "n", 4L } }) == 5L, "Long addition");
            Check(new Expression("Abs(2-5)").Evaluate<int>() == 3, "Legacy evaluation");

            try
            {
                new Expression<Order, int>("[Missing]").Evaluate(order);
            }
            catch (ExpressiveException error) when (error.InnerException is ArgumentException)
            {
                return "All Playground checks passed.";
            }
            throw new InvalidOperationException("Expected an error for a missing model variable.");
        }

        private static void Check(bool passed, string name)
        {
            if (!passed)
            {
                throw new InvalidOperationException(name + " failed.");
            }
        }
    }
}
