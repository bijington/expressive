using Expressive.Expressions;
using Expressive.Functions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expressive.Tests
{
    public static class ConcurrentEvaluationTests
    {
        [TestCase(ExpressiveOptions.None)]
        [TestCase(ExpressiveOptions.NoCache)]
        public static void ConcurrentReadersSeeCompleteMetadataAndIndependentInputs(ExpressiveOptions options)
        {
            var expression = new Typed.Expression<int>("[x] + [y]", options);
            Parallel.For(0, 256, i =>
            {
                var values = new Dictionary<string, ExpressiveValue> { ["x"] = i, ["y"] = 2 };
                if (!expression.ReferencedVariables.SequenceEqual(new[] { "x", "y" }) || expression.Evaluate(values) != i + 2)
                {
                    throw new InvalidOperationException("Inconsistent expression snapshot.");
                }
            });
        }

        private sealed class Capture : FunctionBase
        {
            public override string Name => "Capture";

            public override object Evaluate(IExpression[] parameters, Context context)
            {
                Thread.Yield();
                return this.Variables["x"];
            }
        }

        [Test]
        public static void LegacyFunctionSharedAcrossContextsRestoresItsVariables()
        {
            var original = new Dictionary<string, object>();
            var capture = new Capture { Variables = original };
            var expressions = new[] { new Expression("Capture()"), new Expression("Capture()") };
            foreach (var expression in expressions)
            {
                expression.RegisterFunction(capture);
            }
            Parallel.For(0, 1000, i =>
            {
                var actual = expressions[i % 2].Evaluate<int>(new Dictionary<string, object> { ["x"] = i });
                if (actual != i)
                {
                    throw new InvalidOperationException("Shared instance leaked another caller's variables.");
                }
            });
            Assert.AreSame(original, capture.Variables);
        }

        private sealed class Nested : FunctionBase
        {
            public override string Name => "Nested";

            public override object Evaluate(IExpression[] parameters, Context context) =>
                parameters[0].Evaluate(this.Variables);
        }

        [Test]
        public static void ContendedNestedLegacyCallsFailWithoutBlockingOrLeakingState()
        {
            var context = new Context(ExpressiveOptions.None);
            var nested = new Nested();
            context.RegisterFunction(nested);
            var other = new Context(ExpressiveOptions.None);
            other.RegisterFunction(new Nested());
            other.RegisterFunction("Inner", (_, variables) => new Expression("Nested(1)", context).Evaluate(variables));
            using var entered = new ManualResetEventSlim();
            using var resume = new ManualResetEventSlim();
            context.RegisterFunction("Wait", (_, __) =>
            {
                entered.Set();
                return resume.Wait(TimeSpan.FromSeconds(5));
            });
            var first = Task.Run(() => new Expression("Nested(Wait())", context).Evaluate());
            try
            {
                Assert.IsTrue(entered.Wait(TimeSpan.FromSeconds(5)));
                var error = Assert.Throws<Exceptions.ExpressiveException>(() => new Expression("Nested(Inner())", other).Evaluate());
                Assert.That(error.GetBaseException(), Is.TypeOf<InvalidOperationException>());
            }
            finally
            {
                resume.Set();
            }
            Assert.AreEqual(true, first.GetAwaiter().GetResult());
            Assert.IsNull(nested.Variables);
            Assert.AreEqual(2, new Expression("Nested(Nested(2))", context).Evaluate());
        }

        [Test]
        public static void ClockTokensReadLocalTimeOnEvaluation()
        {
            var now = new Typed.Expression<DateTime>("#now#");
            var first = now.Evaluate();
            Assert.IsTrue(SpinWait.SpinUntil(() => now.Evaluate() != first, TimeSpan.FromSeconds(2)));
            Assert.AreEqual(DateTime.Today, new Expression("#TODAY#").Evaluate());
        }
    }
}
