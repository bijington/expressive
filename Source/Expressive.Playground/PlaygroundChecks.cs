using System;
using System.Collections.Generic;
using Expressive.Exceptions;

namespace Expressive.Playground
{
    // Both the WPF menu and the native command-line target run this code.
    internal static class PlaygroundChecks
    {
        private const string Total = "If([Discounted], [Price] * 0.9, [Price]) * [Quantity]";

        private struct Order : IExpressiveModel
        {
            internal int Quantity;
            internal bool Discounted;

            public bool TryGetValue(string name, out ExpressiveValue value)
            {
                switch (name)
                {
                    case "Price": value = 10m; return true;
                    case "Quantity": value = Quantity; return true;
                    case "Discounted": value = Discounted; return true;
                    default: value = default(ExpressiveValue); return false;
                }
            }
        }

        internal static string Run()
        {
            var total = new Expression<Order, decimal>(Total);
            var order = new Order { Quantity = 3, Discounted = true };
            Check(total.Evaluate(order) == 27m, "Discounted model total");
            order.Discounted = false;
            order.Quantity = 4;
            Check(total.Evaluate(order) == 40m, "Updated model total");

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
            if (!passed) throw new InvalidOperationException(name + " failed.");
        }
    }
}
