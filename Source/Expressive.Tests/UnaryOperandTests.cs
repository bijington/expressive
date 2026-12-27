using Expressive.Exceptions;
using NUnit.Framework;

namespace Expressive.Tests
{
    public static class UnaryOperandTests
    {
        [TestCase("-")]
        [TestCase("+")]
        [TestCase("!")]
        [TestCase("not")]
        [TestCase("−")]
        [TestCase("1 + -")]
        [TestCase("!!")]
        public static void MissingOperandIsReportedDuringCompilation(string formula)
        {
            var error = Assert.Throws<ExpressiveException>(() => new Expression(formula).Evaluate());
            Assert.That(error.InnerException, Is.TypeOf<MissingParticipantException>());
            Assert.That(error.Message, Does.Contain("right hand side"));
        }

        [TestCase("-null")]
        [TestCase("+null")]
        [TestCase("!null")]
        public static void ExplicitNullIsAnOperand(string formula) =>
            Assert.That(new Expression(formula).Evaluate(), Is.Null);

        [Test]
        public static void PrefixOperatorsCanBeChained()
        {
            Assert.That(new Typed.Expression<bool>("!!true").Evaluate(), Is.True);
            Assert.That(new Typed.Expression<int>("--2").Evaluate(), Is.EqualTo(2));
        }
    }
}
