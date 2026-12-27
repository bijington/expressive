using Expressive.Exceptions;
using Expressive.Expressions;
using Expressive.Functions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expressive.Tests
{
    public static class AsyncEvaluationTests
    {
        private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

        [TestCase("1 + 3", 4)]
        [TestCase("[missing]", null)]
        public static async Task ObjectCallbackReportsResultOrMissingVariable(string formula, object expected)
        {
            var completion = new TaskCompletionSource<(string Error, object Value)>(TaskCreationOptions.RunContinuationsAsynchronously);
            new Expression(formula).EvaluateAsync((message, value) => completion.SetResult((message, value)));
            var result = await completion.Task.WaitAsync(Timeout).ConfigureAwait(false);
            Assert.AreEqual(expected, result.Value);
            Assert.AreEqual(expected == null ? "The variable 'missing' has not been supplied." : null, result.Error);
        }

        private static Task<(string Error, int Value)> EvaluateAsync(Expression expression, int input)
        {
            var completion = new TaskCompletionSource<(string, int)>(TaskCreationOptions.RunContinuationsAsynchronously);
            expression.EvaluateAsync<int>((message, value) => completion.SetResult((message, value)),
                new Dictionary<string, object> { ["x"] = input });
            return completion.Task.WaitAsync(Timeout);
        }

        [TestCase(ExpressiveOptions.None)]
        [TestCase(ExpressiveOptions.NoCache)]
        public static async Task ConcurrentCallbacksKeepInputsSeparate(ExpressiveOptions options)
        {
            var expression = new Expression("[x] * 3", options);
            var results = await Task.WhenAll(Enumerable.Range(0, 100).Select(i => EvaluateAsync(expression, i))).ConfigureAwait(false);
            for (int i = 0; i < results.Length; i++)
            {
                Assert.IsNull(results[i].Error);
                Assert.AreEqual(i * 3, results[i].Value);
            }
        }

        [Test]
        public static void NullCallbacksAreRejectedSynchronously()
        {
            var expression = new Expression("42");
            Assert.Throws<ArgumentNullException>(() => expression.EvaluateAsync(null));
            Assert.Throws<ArgumentNullException>(() => expression.EvaluateAsync<int>(null));
        }

        private sealed class Forward : FunctionBase
        {
            public override string Name => "Forward";
            public override object Evaluate(IExpression[] parameters, Context context) => parameters[0].Evaluate(this.Variables);
        }

        [Test]
        public static async Task NestedFailureRestoresStateAndAllowsAnotherCall()
        {
            var previous = new Dictionary<string, object>();
            var function = new Forward { Variables = previous };
            var expression = new Expression("Forward(Forward(If([x] = 0, [missing], [x])))");
            expression.RegisterFunction(function);
            var failure = await EvaluateAsync(expression, 0).ConfigureAwait(false);
            Assert.That(failure.Error, Does.Contain("missing"));
            Assert.AreEqual(0, failure.Value);
            Assert.AreSame(previous, function.Variables);

            var success = await EvaluateAsync(expression, 42).ConfigureAwait(false);
            Assert.IsNull(success.Error);
            Assert.AreEqual(42, success.Value);
            Assert.AreSame(previous, function.Variables);
        }

        private sealed class Provider : IVariableProvider
        {
            public bool TryGetValue(string variableName, out object value)
            {
                value = 21;
                return variableName == "x";
            }
        }

        [Test]
        public static void ProviderOverloadsValidateInputsAndReportEvaluationErrors()
        {
            var expression = new Expression("[x] * 2");
            Assert.Throws<ArgumentNullException>(() => expression.Evaluate((IVariableProvider)null));
            Assert.Throws<ArgumentNullException>(() => expression.Evaluate<int>((IVariableProvider)null));
            Assert.AreEqual(42, expression.Evaluate<int>(new Provider()));
            var error = Assert.Throws<ExpressiveException>(() => new Expression("[missing]").Evaluate<int>(new Provider()));
            Assert.That(error.InnerException, Is.TypeOf<ArgumentException>());
        }
    }
}
