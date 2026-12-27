using Expressive.Exceptions;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Expressive.Tests
{
    public static class CheckedArithmeticTests
    {
        [TestCase("123456 * 789456")]
        [TestCase("2147483647 + 1")]
        [TestCase("-2147483647 - 2")]
        [TestCase("-Integer('-2147483648')")]
        [TestCase("Long('9223372036854775807') + 1")]
        [TestCase("Long('-9223372036854775808') - 1")]
        [TestCase("-Long('-9223372036854775808')")]
        [TestCase("Long('9223372036854775807') * 2")]
        [TestCase("Sum(2147483647, 1)")]
        [TestCase("Mean(2147483647, 1)")]
        [TestCase("Average(2147483647, 1)")]
        public static void ReportsIntegerOverflow(string formula)
        {
            var expression = new Expression(formula, ExpressiveOptions.CheckedArithmetic);
            var error = Assert.Throws<ExpressiveException>(() => expression.Evaluate());
            Assert.That(error.GetBaseException(), Is.TypeOf<OverflowException>());
        }

        [TestCase("[items] * 2")]
        [TestCase("[items] + 1")]
        [TestCase("[items] - -1")]
        [TestCase("Sum([items])")]
        [TestCase("Mean([items])")]
        public static void ChecksCollections(string formula)
        {
            var expression = new Expression(formula, ExpressiveOptions.CheckedArithmetic);
            var values = new Dictionary<string, object> { ["items"] = new[] { int.MaxValue, 1 } };
            var error = Assert.Throws<ExpressiveException>(() => expression.Evaluate(values));
            Assert.That(error.GetBaseException(), Is.TypeOf<OverflowException>());
        }

        [Test]
        public static void ChecksEachTypedEvaluationAndPreservesLazyBranches()
        {
            var expression = new Typed.Expression<int>("If([skip], 0, [n] * 2)", ExpressiveOptions.CheckedArithmetic);
            var inputs = new Dictionary<string, ExpressiveValue> { ["skip"] = true, ["n"] = int.MaxValue };
            Assert.AreEqual(0, expression.Evaluate(inputs));
            inputs["skip"] = false;
            var error = Assert.Throws<ExpressiveException>(() => expression.Evaluate(inputs));
            Assert.That(error.GetBaseException(), Is.TypeOf<OverflowException>());
            inputs["n"] = 21;
            Assert.AreEqual(42, expression.Evaluate(inputs));
        }

        [Test]
        public static void PreservesExistingDefaultsAndWiderResults()
        {
            Assert.AreEqual(-1321167872, new Expression("123456 * 789456").Evaluate());
            Assert.AreEqual(-1321167872, new Expression("123456 * 789456", ExpressiveOptions.All).Evaluate());
            Assert.AreEqual(97463079936L, new Typed.Expression<long>("Long(123456) * 789456", ExpressiveOptions.CheckedArithmetic).Evaluate());
        }
    }
}
