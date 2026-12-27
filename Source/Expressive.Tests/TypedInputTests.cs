using Expressive.Exceptions;
using Expressive.Typed;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Expressive.Tests
{
    [TestFixture]
    public class TypedInputTests
    {
        [Test]
        public void TryGetRequiresAnExactNonNullScalar()
        {
            Check(1, 1);
            Check(2L, 2L);
            Check(3m, 3m);
            Check(4d, 4d);
            Check(false, false);
            Check("text", "text");
            Check(DateTime.MinValue, DateTime.MinValue);
            ExpressiveValue number = 1;
            Assert.IsFalse(number.TryGet(out long mismatch));
            Assert.AreEqual(0L, mismatch);
            Assert.IsFalse(number.TryGet(out object boxed));
            Assert.IsNull(boxed);
            Assert.IsFalse(default(ExpressiveValue).TryGet(out string empty));
            Assert.IsNull(empty);
        }

        private static void Check<T>(ExpressiveValue scalar, T expected)
        {
            Assert.IsTrue(scalar.TryGet(out T actual));
            Assert.AreEqual(expected, actual);
        }

        private const string Total = "If([Discounted], [Price] * 0.9, [Price]) * [Quantity]";

        [Test]
        public void ReadsCurrentDictionaryValues()
        {
            var expression = new Expression<decimal>(Total);
            var input = new Dictionary<string, ExpressiveValue>
            {
                ["Price"] = 10m,
                ["Quantity"] = 3,
                ["Discounted"] = true
            };
            Assert.AreEqual(27m, expression.Evaluate(input));
            input["Discounted"] = false;
            input["Quantity"] = 4L;
            Assert.AreEqual(40m, expression.Evaluate(input));
            input.Remove("Price");
            Assert.Throws<ExpressiveException>(() => expression.Evaluate(input));
            input["Price"] = 2.5m;
            Assert.AreEqual(10m, expression.Evaluate(input));
        }

        [Test]
        public void EqualityPreservesNumericTypeAndHashCode()
        {
            ExpressiveValue integer = 1;
            ExpressiveValue other = 1L;
            Assert.IsTrue(integer == ExpressiveValue.FromInt32(1));
            Assert.IsTrue(integer != other);
            Assert.AreEqual(ExpressiveValue.FromDecimal(1m).GetHashCode(), ExpressiveValue.FromDecimal(1.0m).GetHashCode());
            Assert.AreEqual(ExpressiveValue.FromDouble(double.NaN), ExpressiveValue.FromDouble(double.NaN));
        }

        [Test]
        public void PreservesScalarTypesAndNulls()
        {
            var variables = new Dictionary<string, ExpressiveValue> { ["x"] = "hello" };
            var expression = new Expression<ExpressiveValue>("[x]");
            Assert.AreEqual("hello", expression.Evaluate(variables).Get<string>());
            variables["x"] = default;
            Assert.IsTrue(expression.Evaluate(variables).IsNull);
            Assert.AreEqual(2.5, new Expression<ExpressiveValue>("5/2").Evaluate().Get<double>());
            Assert.Throws<ExpressiveException>(() => new Expression<int>("5/2").Evaluate());
        }

#if NETCOREAPP
        [Test]
        public void UpdatedInputsAndResultsDoNotAllocateAfterWarmup()
        {
            var dictionary = new Expression<decimal>(Total);
            var values = new Dictionary<string, ExpressiveValue>
            {
                ["Price"] = 10m,
                ["Quantity"] = 3,
                ["Discounted"] = true
            };
            decimal result = 0;
            long start = 0;
            for (int i = 0; i < 1100; i++)
            {
                if (i == 100)
                {
                    start = System.GC.GetAllocatedBytesForCurrentThread();
                }

                values["Quantity"] = i;
                result = dictionary.Evaluate(values);
            }
            long bytes = System.GC.GetAllocatedBytesForCurrentThread() - start;
            Assert.AreEqual(9891m, result);
            Assert.AreEqual(0L, bytes);
        }
#endif
    }
}
