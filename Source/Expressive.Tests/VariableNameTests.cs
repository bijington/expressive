using NUnit.Framework;
using System.Collections.Generic;

namespace Expressive.Tests
{
    public static class VariableNameTests
    {
        [TestCase(@"[\[a\]]", "[a]")]
        [TestCase(@"[a\]b]", "a]b")]
        [TestCase(@"[a\\]", @"a\")]
        [TestCase(@"[a\b]", @"a\b")]
        [TestCase(@"[\\\[a\]]", @"\[a]")]
        public static void EscapesRoundTrip(string token, string name)
        {
            var expression = new Expression(token);
            var inputs = new Dictionary<string, object> { [name] = "a", [@"\a\"] = "b" };
            Assert.That(expression.Evaluate(inputs), Is.EqualTo("a"));
            Assert.That(expression.ReferencedVariables, Is.EqualTo(new[] { name }));
            var typed = new Typed.Expression<int>(token + " + " + token);
            Assert.That(typed.Evaluate(new Dictionary<string, ExpressiveValue> { [name] = 2 }), Is.EqualTo(4));
            Assert.That(typed.ReferencedVariables, Is.EqualTo(new[] { name }));
        }
    }
}
