#if NETCOREAPP
using Expressive.Typed;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Expressive.Tests
{
    [TestFixture]
    public class BuiltInAllocationTests
    {
        [Test]
        public void CachedResultProbesDoNotAllocateOnMatchOrMismatch()
        {
            var expression = new Expression<ExpressiveValue>("21 * 2");
            var initial = expression.Evaluate();
            Assert.IsFalse(initial.TryGet(out long _));
            Assert.IsTrue(initial.TryGet(out int _));

            long start = GC.GetAllocatedBytesForCurrentThread();
            int total = 0;
            for (int i = 0; i < 1000; i++)
            {
                var result = expression.Evaluate();
                if (!result.TryGet(out long _) && result.TryGet(out int value))
                {
                    total += value;
                }
            }
            long bytes = GC.GetAllocatedBytesForCurrentThread() - start;

            Assert.AreEqual(42000, total);
            Assert.AreEqual(0L, bytes);
        }

        [Test]
        public void NestedStatisticsKeepIndependentState()
        {
            Assert.AreEqual(4m, new Expression<decimal>("Median(1, Median(9, 4, 2), 7)").Evaluate());
            Assert.AreEqual(2, new Expression<int>("Mode(2, Mode(1, 1, 2), 1, 2)").Evaluate());
            Assert.AreEqual(2, new Expression<int>("Mode(2, 1, 1, 2)").Evaluate());
            Assert.IsTrue(new Expression<ExpressiveValue>("Mode(null, 1, null)").Evaluate().IsNull);
        }

        [Test]
        public void DateValuesRetainKindAndCompareByTicks()
        {
            var utc = new DateTime(2024, 2, 28, 10, 0, 0, DateTimeKind.Utc);
            var variables = new Dictionary<string, ExpressiveValue> { ["date"] = utc };
            var result = new Expression<DateTime>("AddDays([date], 1)").Evaluate(variables);
            Assert.AreEqual(utc.AddDays(1), result);
            Assert.AreEqual(DateTimeKind.Utc, result.Kind);
            ExpressiveValue local = DateTime.SpecifyKind(utc, DateTimeKind.Local);
            Assert.AreEqual(variables["date"], local);
            Assert.AreEqual(variables["date"].GetHashCode(), local.GetHashCode());
        }

        [Test]
        public void RegexTracksChangesToThePattern()
        {
            var expression = new Expression<bool>("Regex('abc', [pattern])");
            var variables = new Dictionary<string, ExpressiveValue> { ["pattern"] = "^a" };
            Assert.IsTrue(expression.Evaluate(variables));
            variables["pattern"] = "^b";
            Assert.IsFalse(expression.Evaluate(variables));
        }

        [TestCase("Regex([s], '^a')")]
        [TestCase("Median(1, Median(9, [n], 2), 7)")]
        [TestCase("Mode([n], Mode(1, 1, 2), 1, 2)")]
        [TestCase("Date([date])")]
        [TestCase("AddDays([date], [n]) > [date]")]
        [TestCase("([n] + 1) > null")]
        [TestCase("([n] + 1) * null")]
        [TestCase("([n] - 1) == true")]
        [TestCase("Integer([n] / 2)")]
        [TestCase("If([n] > 1, [n], 0)")]
        [TestCase("Max([n], 4, 6)")]
        [TestCase("IndexOf([n] + 1, 3)")]
        [TestCase("YearOf(AddDays(#2020-01-01#, [n] + 1))")]
        [TestCase("HoursBetween(#2020-01-01#, AddHours(#2020-01-01#, [n]))")]
        [TestCase("Length([s]) + IndexOf([s], 'b', [n] - 2)")]
        [TestCase("Contains([s], 'b')")]
        [TestCase("StartsWith([s], 'a')")]
        [TestCase("EndsWith([s], 'c')")]
        [TestCase("Mean([n], [n] + 1, 7)")]
        [TestCase("Average([n], 4, 6)")]
        [TestCase("Median([n], 4, 6)")]
        [TestCase("Mode([n], 4, [n])")]
        [TestCase("Abs(-[n]) + Sum([n], 4)")]
        [TestCase("([n] * 2 + 1) > 3")]
        public void CachedScalarEvaluationDoesNotAllocate(string formula) =>
            VerifyCachedAllocations(formula, ExpressiveOptions.None);

        [Test]
        public void CheckedScalarEvaluationDoesNotAllocate() =>
            VerifyCachedAllocations("Sum(-[n], [n] * 3, [n] - 1)", ExpressiveOptions.CheckedArithmetic);

        private static void VerifyCachedAllocations(string formula, ExpressiveOptions options)
        {
            var variables = new Dictionary<string, ExpressiveValue> { ["n"] = 2, ["s"] = "abc", ["date"] = new DateTime(2020, 1, 1) };
            var expression = new Expression<ExpressiveValue>(formula, options);
            var expected = expression.Evaluate(variables);
            for (int i = 0; i < 100; i++)
            {
                expression.Evaluate(variables);
            }

            long start = GC.GetAllocatedBytesForCurrentThread();
            ExpressiveValue result = default;
            for (int i = 0; i < 1000; i++)
            {
                result = expression.Evaluate(variables);
            }

            long bytes = GC.GetAllocatedBytesForCurrentThread() - start;

            Assert.AreEqual(expected, result);
            Assert.AreEqual(0L, bytes);
        }
    }
}
#endif
