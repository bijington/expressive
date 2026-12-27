using Expressive.Exceptions;
using Expressive.Typed;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Expressive.Tests
{
    [TestFixture]
    public class PublicApiMigrationTests
    {
        [Test]
        public void ScalarMigrationPreservesDecimalResult()
        {
            const string formula = "[Price] * [Quantity]";
            var inputs = new Dictionary<string, object> { ["Price"] = 10m, ["Quantity"] = 3 };
            var original = new Expression(formula);
            var typed = new Dictionary<string, ExpressiveValue> { ["Price"] = 10m, ["Quantity"] = 3 };

            Assert.AreEqual(typeof(decimal), original.Evaluate(inputs).GetType());
            Assert.AreEqual(30m, original.Evaluate<decimal>(inputs));
            Assert.AreEqual(30m, new Expression<decimal>(formula).Evaluate(typed));
        }

        [Test]
        public void TypedDictionaryRequiresItsOwnCaseInsensitiveComparer()
        {
            const string formula = "[price]";
            const ExpressiveOptions options = ExpressiveOptions.IgnoreCaseForParsing;
            var original = new Expression(formula, options);
            var inputs = new Dictionary<string, object> { ["Price"] = 10m };
            var typed = new Expression<decimal>(formula, options);
            var values = new Dictionary<string, ExpressiveValue> { ["Price"] = 10m };

            Assert.Throws<ExpressiveException>(() => typed.Evaluate(values));
            var matching = new Dictionary<string, ExpressiveValue>(values, StringComparer.OrdinalIgnoreCase);
            Assert.AreEqual(original.Evaluate<decimal>(inputs), typed.Evaluate(matching));
        }
    }
}
