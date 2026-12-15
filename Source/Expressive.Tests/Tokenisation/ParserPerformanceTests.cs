using Expressive.Operators;
using Expressive.Tokenisation;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Expressive.Tests.Tokenisation
{
    public static class ParserPerformanceTests
    {
        [Test]
        public static void SharedExtractorsRespectContextAndRegistrationChanges()
        {
            var context = new Context(ExpressiveOptions.IgnoreCaseForParsing);
            var functions = KeywordTokenExtractor.Functions;
            var operators = KeywordTokenExtractor.Operators;
            const string input = "  aBsExtra(1)**2";
            Assert.AreEqual("aBs", functions.ExtractToken(input, 2, context).CurrentToken);
            Assert.AreEqual("*", operators.ExtractToken(input, 13, context).CurrentToken);

            context.RegisterTypedFunction("AbsExtra", args => args.Evaluate(0));
            context.RegisterTypedOperator("**", OperatorPrecedence.Multiply, args => args.Evaluate(0));
            Assert.AreEqual("aBsExtra", functions.ExtractToken(input, 2, context).CurrentToken);
            Assert.AreEqual("**", operators.ExtractToken(input, 13, context).CurrentToken);

            var other = new Context(ExpressiveOptions.None);
            Assert.IsNull(functions.ExtractToken(input, 2, other));
            Assert.AreEqual("*", operators.ExtractToken(input, 13, other).CurrentToken);

            context.UnregisterFunction("ABSEXTRA");
            context.UnregisterOperator("**");
            Assert.AreEqual("aBs", functions.ExtractToken(input, 2, context).CurrentToken);
            Assert.AreEqual("*", operators.ExtractToken(input, 13, context).CurrentToken);
        }

        [Test]
        public static void ParserSeesNewAndReplacedFunctionsAfterFirstCompilation()
        {
            var context = new Context(ExpressiveOptions.None);
            var parser = new ExpressionParser(context);
            var names = new List<string>();
            parser.CompileExpression("Abs(1)", names);
            context.RegisterFunction("AbsExtra", (args, vars) => 3);
            Assert.AreEqual(3, parser.CompileExpression("AbsExtra(1)", names).Evaluate(null));
            context.RegisterTypedFunction("AbsExtra", args => 4, force: true);
            Assert.AreEqual(4, parser.CompileExpression("AbsExtra(1)", names).Evaluate(null));
        }

        [Test]
        public static void UnknownRunsKeepSourceOffsets()
        {
            var scanner = new Tokeniser(new Context(ExpressiveOptions.None), new[] { KeywordTokenExtractor.Operators });
            var tokens = scanner.Tokenise("  xyz+yz  q");
            CollectionAssert.AreEqual(new[] { "xyz", "+", "yz", "q" }, tokens.Select(t => t.CurrentToken));
            CollectionAssert.AreEqual(new[] { 2, 5, 6, 10 }, tokens.Select(t => t.StartIndex));
        }

        [Test]
        public static void FailedKeywordLookupsDoNotAllocateAfterWarmup()
        {
            var context = new Context(ExpressiveOptions.IgnoreCaseForParsing);
            var extractor = KeywordTokenExtractor.Functions;
            const string input = "DefinitelyMissing(1)";
            Assert.IsNull(extractor.ExtractToken(input, 0, context));

            long start = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++)
            {
                extractor.ExtractToken(input, 0, context);
            }

            long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
            Assert.AreEqual(0L, allocated);
        }

        [Test]
        public static void CompilingLongChainsHasLinearAllocationGrowth()
        {
            var parser = new ExpressionParser(new Context(ExpressiveOptions.None));
            long Measure(int terms)
            {
                var formula = string.Join("+", Enumerable.Repeat("1", terms));
                var variables = new List<string>();
                parser.CompileExpression(formula, variables);
                long start = GC.GetAllocatedBytesForCurrentThread();
                var expression = parser.CompileExpression(formula, variables);
                long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
                Assert.AreEqual(terms, expression.Evaluate(null));
                return bytes;
            }

            long small = Measure(64);
            Assert.Less(Measure(256), 5 * small);
        }
    }
}
