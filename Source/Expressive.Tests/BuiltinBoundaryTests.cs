using Expressive.Exceptions;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Expressive.Tests
{
    public static class BuiltinBoundaryTests
    {
        [TestCase("Random(2, 2)", 2)]
        [TestCase("Random(-1, 0)", -1)]
        [TestCase("Random('a', 'b')", null)]
        [TestCase("Substring('abc', 3, 0)", "")]
        [TestCase("Substring('abc', 0, 3)", "abc")]
        [TestCase("Substring(null, [missing], [missing])", null)]
        [TestCase("IndexOf('abc', 'z')", -1)]
        [TestCase("In(2, 1, 2, [missing])", true)]
        [TestCase("Sign(null)", null)]
        [TestCase("Sign('x')", null)]
        public static void HandlesBoundaryValues(string formula, object expected)
        {
            Assert.That(new Expression(formula).Evaluate(), Is.EqualTo(expected));
        }

        [TestCase("Random(Double(1), 3)")]
        [TestCase("Random(1, Double(3))")]
        public static void RandomPromotesMixedBounds(string formula)
        {
            Assert.That(new Expression(formula).Evaluate(), Is.TypeOf<double>().And.GreaterThanOrEqualTo(1d).And.LessThan(3d));
        }

        [TestCase((short)-1, -1)]
        [TestCase((ushort)0, 0)]
        [TestCase((sbyte)-128, -1)]
        [TestCase(uint.MaxValue, 1)]
        [TestCase(float.Epsilon, 1)]
        public static void SignAcceptsNumericVariables(object value, int expected)
        {
            Assert.That(new Expression("Sign([x])").Evaluate(new Dictionary<string, object> { ["x"] = value }), Is.EqualTo(expected));
        }

        [TestCase("Substring('abc', -1, 1)")]
        [TestCase("Substring('abc', 2, 2)")]
        [TestCase("Substring('abc', 0, -1)")]
        [TestCase("Random(3, 1)")]
        public static void ReportsInvalidBounds(string formula)
        {
            var error = Assert.Throws<ExpressiveException>(() => new Expression(formula).Evaluate());
            Assert.That(error.GetBaseException(), Is.TypeOf<ArgumentOutOfRangeException>());
        }
    }
}
