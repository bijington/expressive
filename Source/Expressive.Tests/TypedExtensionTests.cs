using Expressive.Exceptions;
using Expressive.Functions;
using Expressive.Operators;
using Expressive.Typed;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Expressive.Tests
{
    [TestFixture]
    public class TypedExtensionTests
    {
        private sealed class Choose : ITypedFunction
        {
            public string Name => "Choose";

            public ExpressiveValue Evaluate(ExpressionArguments arguments)
            {
                arguments.RequireCount(3);
                return arguments.Evaluate(arguments.Evaluate<bool>(0) ? 1 : 2);
            }
        }

        private sealed class Product : ITypedOperator
        {
            public string Tag => "**";
            public OperatorPrecedence Precedence => OperatorPrecedence.Multiply;
            public int OperandCount => 2;

            public ExpressiveValue Evaluate(ExpressionArguments arguments) =>
                arguments.Evaluate<int>(0) * arguments.Evaluate<int>(1);
        }

        private readonly struct Input : IExpressiveModel
        {
            private readonly int number;

            internal Input(int number) => this.number = number;

            public bool TryGetValue(string name, out ExpressiveValue value)
            {
                value = this.number;
                return name == "number";
            }
        }

        private static Context CreateContext()
        {
            var context = new Context(ExpressiveOptions.None);
            context.RegisterTypedFunction(new Choose());
            context.RegisterTypedOperator(new Product());
            context.RegisterTypedFunction("Square", args =>
            {
                args.RequireCount(1);
                var value = args.Evaluate<int>(0);
                return value * value;
            });
            context.RegisterTypedOperator("~", OperatorPrecedence.UnaryMinus, args => -args.Evaluate<int>(0), operandCount: 1);
            return context;
        }

        [Test]
        public void FunctionsAndOperatorsWorkWithAllInputPaths()
        {
            const string formula = "1 + Choose(true, Square([number]), [missing]) ** 2";
            var context = CreateContext();
            Assert.AreEqual(19, new Expression<Input, int>(formula, context).Evaluate(new Input(3)));
            var variables = new Dictionary<string, ExpressiveValue> { ["number"] = 4 };
            Assert.AreEqual(33, new Expression<int>(formula, context).Evaluate(variables));
            Assert.AreEqual(51, new Expression(formula, context).Evaluate(new Dictionary<string, object> { ["number"] = 5 }));
            Assert.AreEqual(7, new Expression<int>("~2 + Square(3)", context).Evaluate());
        }

        [Test]
        public void PrefixOperatorsCanBeChained()
        {
            var context = CreateContext();
            Assert.AreEqual(6, new Expression<int>("~~3 ** 2", context).Evaluate());
            Assert.AreEqual(-6, new Expression<int>("2 ** ~3", context).Evaluate());
        }

        [Test]
        public void LazyOperatorSkipsEitherOperandAndPreservesSideEffects()
        {
            var context = CreateContext();
            int reads = 0;
            context.RegisterTypedFunction("Next", args => ++reads);
            context.RegisterTypedOperator("=>", OperatorPrecedence.Or, args => args.Evaluate(1));
            context.RegisterTypedOperator("??", OperatorPrecedence.NullCoalescing, args =>
            {
                var left = args.Evaluate(0);
                return left.IsNull ? args.Evaluate(1) : left;
            }, force: true);
            Assert.AreEqual(1, new Expression<int>("[missing] => Next()", context).Evaluate());
            Assert.AreEqual(2, new Expression<int>("Next() ?? [missing]", context).Evaluate());
            Assert.AreEqual(3, new Expression<int>("null ?? Next()", context).Evaluate());
            Assert.AreEqual(3, reads);
        }

        [Test]
        public void SupportsNullVariableLookupAndNestedCalls()
        {
            var context = CreateContext();
            context.RegisterTypedFunction("Read", args =>
                args.TryGetVariable("number", out var value) ? value : args.Evaluate(0));
            var expression = new Expression<ExpressiveValue>("Read(Square(3))", context);
            var variables = new Dictionary<string, ExpressiveValue>();
            Assert.AreEqual(9, expression.Evaluate(variables).Get<int>());
            variables["number"] = default;
            Assert.IsTrue(expression.Evaluate(variables).IsNull);
            Assert.AreEqual(4, new Expression<Input, int>("Read([missing])", context).Evaluate(new Input(4)));
            Assert.AreEqual(7, new Expression("Read(3)", context).Evaluate(
                new Dictionary<string, object> { ["number"] = new Expression("4+3") }));
        }

        [Test]
        public void ReentrantCallsKeepTheirOwnInputs()
        {
            var context = CreateContext();
            Expression<Input, int> expression = null;
            context.RegisterTypedFunction("Reenter", args =>
            {
                if (args.Evaluate<int>(0) == 0)
                {
                    return 0;
                }

                var nested = expression.Evaluate(new Input(0));
                return nested + args.Evaluate<int>(0);
            });
            expression = new Expression<Input, int>("Reenter([number])", context);
            Assert.AreEqual(5, expression.Evaluate(new Input(5)));
            Assert.AreEqual(8, expression.Evaluate(new Input(8)));
        }

        [Test]
        public void TypedAndLegacyRegistrationsShareNamesAndReplacementRules()
        {
            var context = new Context(ExpressiveOptions.IgnoreCaseForParsing | ExpressiveOptions.NoCache);
            context.RegisterFunction("Answer", (args, values) => 41);
            var expression = new Expression<int>("answer() + 1", context);
            Assert.AreEqual(42, expression.Evaluate());
            Assert.Throws<FunctionNameAlreadyRegisteredException>(() => context.RegisterTypedFunction("Answer", args => 0));
            context.RegisterTypedFunction("Answer", args => 99, force: true);
            Assert.AreEqual(100, expression.Evaluate());
            Assert.Throws<OperatorNameAlreadyRegisteredException>(() =>
                context.RegisterTypedOperator("+", OperatorPrecedence.Add, args => 0));
            context.RegisterTypedOperator("+", OperatorPrecedence.Add, args => args.Evaluate(0), force: true);
            Assert.AreEqual(99, expression.Evaluate());
            context.UnregisterFunction("Answer");
            context.UnregisterOperator("+");
            Assert.Throws<ExpressiveException>(() => expression.Evaluate());
        }

        [Test]
        public void RejectsInvalidRegistrations()
        {
            var context = CreateContext();
            Assert.Throws<ArgumentNullException>(() => context.RegisterTypedFunction("Custom", null));
            Assert.Throws<ArgumentNullException>(() => context.RegisterTypedOperator(null));
            Assert.Throws<ArgumentException>(() => context.RegisterTypedOperator("", OperatorPrecedence.Add, args => 1));
            Assert.Throws<ArgumentException>(() => context.RegisterTypedFunction(" ", args => 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => context.RegisterTypedOperator(":", OperatorPrecedence.Minimum, args => 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => context.RegisterTypedOperator(":", OperatorPrecedence.Add, args => 1, 3));
        }

        [TestCase("Square()", typeof(ParameterCountMismatchException))]
        [TestCase("Square(1, [missing])", typeof(ParameterCountMismatchException))]
        [TestCase("Square(1.5)", typeof(InvalidCastException))]
        [TestCase("First()", typeof(ArgumentOutOfRangeException))]
        [TestCase("1 **", typeof(MissingParticipantException))]
        [TestCase("** 1", typeof(MissingParticipantException))]
        [TestCase("~", typeof(MissingParticipantException))]
        public void PreservesEvaluationExceptions(string formula, Type expected)
        {
            var context = CreateContext();
            context.RegisterTypedFunction("First", args => args.Evaluate(0));
            var error = Assert.Throws<ExpressiveException>(() => new Expression<int>(formula, context).Evaluate());
            Assert.IsInstanceOf(expected, error.InnerException);
        }

#if NETCOREAPP
        [Test]
        public void CachedCallbacksAllocateNoManagedMemory()
        {
            var context = CreateContext();
            const string formula = "Choose(true, Square([number]) ** 2, [missing])";
            var model = new Expression<Input, int>(formula, context);
            var dictionary = new Expression<int>(formula, context);
            var variables = new Dictionary<string, ExpressiveValue> { ["number"] = 3 };
            long start = 0;
            int sum = 0;
            for (int i = 0; i < 1100; i++)
            {
                if (i == 100)
                {
                    start = GC.GetAllocatedBytesForCurrentThread();
                }

                variables["number"] = i % 10;
                sum += dictionary.Evaluate(variables) + model.Evaluate(new Input(i % 10));
            }
            long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
            Assert.AreEqual(125400, sum);
            Assert.AreEqual(0L, bytes);
        }
#endif
    }
}
