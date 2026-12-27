using Expressive.Helpers;
using NUnit.Framework;
using System.Collections.Generic;

namespace Expressive.Tests.Helpers
{
    public static class ComparisonTests
    {
        [TestCase("4.0 < [f]", true)]
        [TestCase("[f] > 4", true)]
        [TestCase("[f] = 4", false)]
        [TestCase("Double(4) < [f]", true)]
        [TestCase("[f] < 4.5", true)]
        [TestCase("[f] > Long(4)", true)]
        public static void FloatKeepsFractionInMixedComparisons(string formula, bool expected)
        {
            var inputs = new Dictionary<string, object> { ["f"] = 4.3f };
            Assert.That(new Expression(formula).Evaluate(inputs), Is.EqualTo(expected));
        }

        [Test]
        public static void IntegersAreNotRoundedToSinglePrecision()
        {
            var context = new Context(ExpressiveOptions.None);
            Assert.That(Comparison.CompareUsingMostPreciseType(9007199254740993L, 9007199254740992f, context), Is.Positive);
            Assert.That(Comparison.CompareUsingMostPreciseType((float)long.MaxValue, long.MaxValue, context), Is.Positive);
            Assert.That(Comparison.CompareUsingMostPreciseType(ulong.MaxValue, (float)ulong.MaxValue, context), Is.Negative);
            Assert.That(Comparison.CompareUsingMostPreciseType(16777217, 16777216f, context), Is.Positive);
            Assert.That(Comparison.CompareUsingMostPreciseType(16777216f, 16777217, context), Is.Negative);
        }

        [Test]
        public static void CompareUsingMostPreciseTypeWithNullContextShouldThrowArgumentNullException() =>
            Assert.That(() => Comparison.CompareUsingMostPreciseType(null, null, null), Throws.ArgumentNullException);
    }
}
