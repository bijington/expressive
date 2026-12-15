using Expressive.Expressions;
using Expressive.Expressions.Binary.Logical;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;

namespace Expressive.Tests.Expressions.Binary.Logical
{
    [TestFixture]
    public class AndExpressionTests
    {
        [Test]
        public void TestBothTrueEvaluate()
        {
            var expression = new AndExpression(
                MockExpression.ThatEvaluatesTo(true),
                MockExpression.ThatEvaluatesTo(true),
                new Context(ExpressiveOptions.None));

            Assert.AreEqual(true, expression.Evaluate(null));
        }

        [Test]
        public void TestLeftTrueEvaluate()
        {
            var expression = new AndExpression(
                MockExpression.ThatEvaluatesTo(true),
                MockExpression.ThatEvaluatesTo(false),
                new Context(ExpressiveOptions.None));

            Assert.AreEqual(false, expression.Evaluate(null));
        }

        [Test]
        public void TestNeitherTrueEvaluate()
        {
            var expression = new AndExpression(
                MockExpression.ThatEvaluatesTo(false),
                MockExpression.ThatEvaluatesTo(false),
                new Context(ExpressiveOptions.None));

            Assert.AreEqual(false, expression.Evaluate(null));
        }

        [Test]
        public void TestRightTrueEvaluate()
        {
            var expression = new AndExpression(
                MockExpression.ThatEvaluatesTo(false),
                MockExpression.ThatEvaluatesTo(true),
                new Context(ExpressiveOptions.None));

            Assert.AreEqual(false, expression.Evaluate(null));
        }

        [Test]
        public void TestShortCircuit()
        {
            var rightHandMock = new Mock<IExpression>();

            var expression = new AndExpression(
                MockExpression.ThatEvaluatesTo(false),
                rightHandMock.Object,
                new Context(ExpressiveOptions.None));

            expression.Evaluate(null);

            rightHandMock.Verify(e => e.Evaluate(It.IsAny<IDictionary<string, object>>()), Times.Never);
        }
    }
}
