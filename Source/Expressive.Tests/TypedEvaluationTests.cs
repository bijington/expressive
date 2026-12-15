using Expressive.Exceptions;
using Expressive.Helpers;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Expressive.Tests
{
    [TestFixture]
    public class TypedEvaluationTests
    {
        [Test]
        public void CachedOperatorsFollowRuntimeTypes()
        {
            var variables = new Dictionary<string, object>();
            var values = new object[] { 7, 4L, 1.5d, 2.5m };
            var operations = new Dictionary<string, Func<object, object, object>>
            {
                { "+", Numbers.Add }, { "-", Numbers.Subtract }, { "*", Numbers.Multiply },
                { "%", Numbers.Modulus },
                { "/", (a, b) => a is decimal || b is decimal || a is double || b is double
                    ? Numbers.Divide(a, b) : Numbers.Divide(Convert.ToDouble(a, System.Globalization.CultureInfo.InvariantCulture), b) }
            };
            foreach (var op in operations)
            {
                var expression = new Expression("[a]" + op.Key + "[b]");
                foreach (var a in values)
                {
                    foreach (var b in values)
                    {
                        variables["a"] = a;
                        variables["b"] = b;
                        var expected = op.Value(a, b);
                        Assert.AreEqual(expected, expression.Evaluate(variables));
                        if (expected is int i)
                        {
                            Assert.AreEqual(i, expression.Evaluate<int>(variables));
                        }

                        if (expected is long l)
                        {
                            Assert.AreEqual(l, expression.Evaluate<long>(variables));
                        }

                        if (expected is double d)
                        {
                            Assert.AreEqual(d, expression.Evaluate<double>(variables));
                        }

                        if (expected is decimal m)
                        {
                            Assert.AreEqual(m, expression.Evaluate<decimal>(variables));
                        }
                    }
                }
            }
        }

        [Test]
        public void LogicalAndConditionalBranchesStayLazy()
        {
            Assert.IsTrue(new Expression("true || [missing]").Evaluate<bool>());
            Assert.IsFalse(new Expression("false && [missing]").Evaluate<bool>());
            Assert.AreEqual(4, new Expression("If(2*3 > 5, Abs(1-5), [missing])").Evaluate<int>());
            Assert.IsTrue(new Expression("!(3 < 2) && 5/2 == 2.5").Evaluate<bool>());
        }

        [Test]
        public void MixedOperandsEvaluateOnceAndCustomFunctionsWin()
        {
            int calls = 0;
            var context = new Context(ExpressiveOptions.None);
            context.RegisterFunction("Abs", (parameters, variables) =>
            {
                calls++;
                return "2";
            }, true);
            Assert.AreEqual(3m, new Expression("1+Abs(1)", context).Evaluate<decimal>());
            Assert.AreEqual(1, calls);
        }

        [Test]
        public void GenericResultsPreserveCastAndNullSemantics()
        {
            Assert.AreEqual(3, new Expression("1+2").Evaluate<int?>());
            Assert.IsNull(new Expression("null").Evaluate<int?>());
            Assert.AreEqual(2.5, new Expression("5/2").Evaluate<double>());
            try
            {
                new Expression("5/2").Evaluate<int>();
                Assert.Fail();
            }
            catch (ExpressiveException ex)
            {
                Assert.IsInstanceOf<InvalidCastException>(ex.InnerException);
            }
        }

        [Test]
        public void NonFiniteValuesAndOverflowFollowNumericHelpers()
        {
            var variables = new Dictionary<string, object> { { "x", double.NaN } };
            Assert.IsTrue(double.IsNaN(new Expression("[x]+1.5").Evaluate<double>(variables)));
            Assert.IsTrue(new Expression("[x] < 0").Evaluate<bool>(variables));
            Assert.AreEqual(int.MinValue, new Expression("2147483647+1").Evaluate<int>());
            Assert.AreEqual(double.PositiveInfinity, new Expression("1/0").Evaluate<double>());
        }

        [Test]
        public void ArraysAndStringsUseExistingRules()
        {
            var variables = new Dictionary<string, object> { { "x", new[] { 1, 2 } } };
            var expression = new Expression("1+[x]");
            CollectionAssert.AreEqual(new object[] { 2, 3 }, expression.Evaluate<object[]>(variables));
            variables["x"] = "4";
            Assert.AreEqual(5m, expression.Evaluate<decimal>(variables));
            variables["x"] = null;
            Assert.IsNull(expression.Evaluate(variables));
            variables["x"] = 5;
            Assert.AreEqual(6, expression.Evaluate<int>(variables));
        }

#if NETCOREAPP
        [Test]
        public void CachedScalarOperatorsDoNotAllocate()
        {
            var variables = new Dictionary<string, object>
            {
                { "i", 4 }, { "l", 5L }, { "d", 1.5 }, { "m", 2.5m }
            };
            CheckAllocation<int>("If([i]>0, Abs(1-[i]), 0)", variables);
            CheckAllocation<int>("([i]+1) << 2", variables);
            CheckAllocation<int>("Sum([i], Max(1, 2), Min([i], 3))", variables);
            CheckAllocation<double>("Sqrt(Pow(Double([i]), 2))", variables);
            CheckAllocation<bool>("In([i], 1, 2, 4)", variables);
            CheckAllocation<long>("[i]*[l]+1", variables);
            CheckAllocation<double>("[d]*[i]/2", variables);
            CheckAllocation<decimal>("[m]*[i]-1", variables);
            CheckAllocation<bool>("[m]>1 && [l]+[i]>0", variables);
        }

        private static void CheckAllocation<T>(string input, IDictionary<string, object> variables)
        {
            var expression = new Expression(input);
            var result = expression.Evaluate<T>(variables);
            for (int i = 0; i < 100; i++)
            {
                result = expression.Evaluate<T>(variables);
            }

            long start = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++)
            {
                result = expression.Evaluate<T>(variables);
            }

            long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
            GC.KeepAlive(result);
            Assert.AreEqual(0L, allocated, input);
        }
#endif
    }
}
