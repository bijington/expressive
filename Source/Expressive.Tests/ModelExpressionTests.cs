using Expressive.Exceptions;
using Expressive.Typed;
using NUnit.Framework;
using System;

namespace Expressive.Tests
{
    [TestFixture]
    public class ModelExpressionTests
    {
        [Test]
        public void DiscoversVariablesAcrossBranchesWithoutEvaluating()
        {
            const string formula = "If(true, [Quantity], [Missing])";
            var expected = new[] { "Quantity", "Missing" };
            CollectionAssert.AreEquivalent(expected, new Expression<int>(formula).ReferencedVariables);
            var expression = new Expression<Line, int>(formula);
            CollectionAssert.AreEquivalent(expected, expression.ReferencedVariables);
            Assert.AreEqual(4, expression.Evaluate(new Line(4)));
        }

        private readonly struct Line : IExpressiveModel
        {
            private readonly int quantity;

            internal Line(int quantity) => this.quantity = quantity;

            public bool TryGetValue(string name, out ExpressiveValue value)
            {
                switch (name)
                {
                    case "Quantity":
                        value = this.quantity;
                        return true;
                    case "Price":
                        value = 2.5m;
                        return true;
                    case "Empty":
                        value = default;
                        return true;
                    default:
                        value = default;
                        return false;
                }
            }
        }

        private sealed class Counter : IExpressiveModel
        {
            internal int Reads
            {
                get; private set;
            }

            public bool TryGetValue(string name, out ExpressiveValue value)
            {
                this.Reads++;
                value = this.Reads;
                return string.Equals(name, "Current", StringComparison.OrdinalIgnoreCase);
            }
        }

        [Test]
        public void ReadsOnlySelectedBranchesAndUsesTheCurrentModel()
        {
            var expression = new Expression<Counter, int>("If(true, [current], [Missing])");
            var counter = new Counter();
            Assert.AreEqual(1, expression.Evaluate(counter));
            Assert.AreEqual(2, expression.Evaluate(counter));
            Assert.AreEqual(1, expression.Evaluate(new Counter()));
            Assert.AreEqual(2, counter.Reads);
        }

        [Test]
        public void DistinguishesNullFromMissing()
        {
            Assert.IsTrue(new Expression<Line, ExpressiveValue>("[Empty]").Evaluate(default).IsNull);
            var expression = new Expression<Line, decimal>("[Missing]");
            var error = Assert.Throws<ExpressiveException>(() => expression.Evaluate(default));
            Assert.IsInstanceOf<ArgumentException>(error.InnerException);
        }

        [Test]
        public void EvaluatesChangingStructInputs()
        {
            var expression = new Expression<Line, decimal>("[Price]*[Quantity]");
            Assert.AreEqual(5m, expression.Evaluate(new Line(2)));
            Assert.AreEqual(15m, expression.Evaluate(new Line(6)));
        }

#if NETCOREAPP
        [Test]
        public void ConstrainedLookupsDoNotBoxStructs()
        {
            var expression = new Expression<Line, decimal>("[Price]*[Quantity]");
            for (int i = 0; i < 100; i++)
            {
                expression.Evaluate(new Line(i));
            }

            decimal result = 0;
            long start = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++)
            {
                result += expression.Evaluate(new Line(i));
            }

            long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
            Assert.AreEqual(1248750m, result);
            Assert.AreEqual(0L, bytes);
        }
#endif
    }
}
