using Expressive.Exceptions;
using NUnit.Framework;
using System;

namespace Expressive.Tests
{
    public static class ParserBoundaryTests
    {
        [TestCase(@"'a\r\n\tb'", "a\r\n\tb")]
        [TestCase(@"'can\'t'", "can't")]
        [TestCase("\"a\\\"b\"", "a\"b")]
        [TestCase(@"'a\\nb'", @"a\nb")]
        [TestCase(@"'a\qb'", @"a\qb")]
        [TestCase(@"'a,(b)[x]\t'", "a,(b)[x]\t")]
        public static void DecodesStringEscapesOnce(string formula, string expected)
        {
            var expression = new Expression(formula);
            Assert.That(expression.Evaluate<string>(), Is.EqualTo(expected));
            Assert.That(expression.Evaluate<string>(), Is.EqualTo(expected));
        }

        [TestCase(1)]
        [TestCase(8)]
        [TestCase(64)]
        public static void RejectsUnbalancedGroups(int depth)
        {
            var prefix = new string('(', depth) + "1";
            foreach (var closingCount in new[] { depth - 1, depth + 1 })
            {
                var expression = new Expression(prefix + new string(')', closingCount));
                var error = Assert.Throws<ExpressiveException>(() => expression.Evaluate());
                Assert.That(error.GetBaseException(), Is.TypeOf<ArgumentException>());
            }
        }

        [TestCase("Sum(1 2)")]
        [TestCase("If(true 1, 2)")]
        [TestCase("Sum(1, Sum(2 3))")]
        public static void ReportsMissingArgumentSeparator(string formula)
        {
            var error = Assert.Catch<ExpressiveException>(() => new Expression(formula).Evaluate());
            Assert.That(error.GetBaseException(), Is.TypeOf<MissingTokenException>());
        }
    }
}
