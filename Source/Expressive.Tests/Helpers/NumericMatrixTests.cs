using Expressive.Helpers;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Expressive.Tests.Helpers
{
    public static class NumericMatrixTests
    {
        private static readonly TypeCode[] Types =
        {
            TypeCode.Byte, TypeCode.SByte, TypeCode.Int16, TypeCode.UInt16, TypeCode.Int32,
            TypeCode.UInt32, TypeCode.Int64, TypeCode.UInt64, TypeCode.Single, TypeCode.Double, TypeCode.Decimal
        };

        private static readonly Func<object, object, object>[] Operations =
        {
            Numbers.Add, Numbers.Subtract, Numbers.Multiply, Numbers.Divide, Numbers.Modulus
        };

        private static bool Signed(TypeCode type) =>
            type == TypeCode.SByte || type == TypeCode.Int16 || type == TypeCode.Int32 || type == TypeCode.Int64;

        private static TypeCode ResultType(TypeCode a, TypeCode b)
        {
            if (a == TypeCode.Decimal || b == TypeCode.Decimal)
            {
                return TypeCode.Decimal;
            }
            if (a == TypeCode.Double || b == TypeCode.Double)
            {
                return TypeCode.Double;
            }
            if (a == TypeCode.Single || b == TypeCode.Single)
            {
                return TypeCode.Single;
            }
            if (a == TypeCode.UInt64 || b == TypeCode.UInt64)
            {
                return TypeCode.UInt64;
            }
            if (a == TypeCode.Int64 || b == TypeCode.Int64)
            {
                return TypeCode.Int64;
            }
            if (a == TypeCode.UInt32 || b == TypeCode.UInt32)
            {
                return Signed(a) || Signed(b) ? TypeCode.Int64 : TypeCode.UInt32;
            }
            return TypeCode.Int32;
        }

        [Test]
        public static void NumericPairsPreserveValueAndPromotedType(
            [ValueSource(nameof(Types))] TypeCode left, [ValueSource(nameof(Types))] TypeCode right)
        {
            var a = Convert.ChangeType(7, left, CultureInfo.InvariantCulture);
            var b = Convert.ChangeType(2, right, CultureInfo.InvariantCulture);
            var context = new Context(ExpressiveOptions.None);
            Assert.That(Comparison.CompareUsingMostPreciseType(a, b, context), Is.Positive);
            Assert.That(Comparison.CompareUsingMostPreciseType(b, a, context), Is.Negative);

            if ((left == TypeCode.UInt64 && Signed(right)) || (right == TypeCode.UInt64 && Signed(left)))
            {
                foreach (var operation in Operations)
                {
                    Assert.Throws<InvalidOperationException>(() => operation(a, b), operation.Method.Name);
                }
                return;
            }

            var type = ResultType(left, right);
            bool fractional = type == TypeCode.Decimal || type == TypeCode.Double || type == TypeCode.Single;
            var expected = new[] { 9m, 5m, 14m, fractional ? 3.5m : 3m, 1m };
            for (int i = 0; i < Operations.Length; i++)
            {
                var actual = Operations[i](a, b);
                Assert.AreEqual(type, Type.GetTypeCode(actual?.GetType()), Operations[i].Method.Name);
                Assert.AreEqual(expected[i], Convert.ToDecimal(actual, CultureInfo.InvariantCulture), Operations[i].Method.Name);
            }
        }

        [Test]
        public static void RejectsBooleanRightOperands([ValueSource(nameof(Types))] TypeCode type)
        {
            var number = Convert.ChangeType(2, type, CultureInfo.InvariantCulture);
            foreach (var operation in Operations)
            {
                Assert.Throws<InvalidOperationException>(() => operation(number, true));
            }
            Assert.Throws<InvalidOperationException>(() => Numbers.Add(true, number));
            Assert.Throws<InvalidOperationException>(() => Numbers.Subtract(true, number));
        }

        [Test]
        public static void NullAndNaNPropagateOnEitherSide()
        {
            foreach (var operation in Operations)
            {
                Assert.IsNull(operation(null, 2));
                Assert.IsNull(operation(2, null));
                Assert.IsNaN((double)operation(double.NaN, 2));
                Assert.IsNaN((double)operation(2, double.NaN));
            }
        }

        [Test]
        public static void ComparisonsHandleNullsEqualValuesAndSpecialFloats()
        {
            var context = new Context(ExpressiveOptions.None);
            int Compare(object a, object b) => Comparison.CompareUsingMostPreciseType(a, b, context);
            Assert.AreEqual(0, Compare(null, null));
            Assert.That(Compare(null, 0), Is.Negative);
            Assert.That(Compare(0, null), Is.Positive);
            Assert.AreEqual(0, Compare(4f, 4));
            Assert.That(Compare(float.NegativeInfinity, long.MinValue), Is.Negative);
            Assert.That(Compare(float.PositiveInfinity, ulong.MaxValue), Is.Positive);
            Assert.That(Compare(float.NaN, 0), Is.Negative);
        }

        [Test]
        public static void CheckedArithmeticRejectsUnsignedOverflowAndUnderflow()
        {
            var inputs = new Dictionary<string, object> { ["max"] = uint.MaxValue, ["one"] = 1u, ["zero"] = 0u };
            foreach (var formula in new[] { "[max] + [one]", "[zero] - [one]", "[max] * [max]" })
            {
                var expression = new Expression(formula, ExpressiveOptions.CheckedArithmetic);
                var error = Assert.Throws<Exceptions.ExpressiveException>(() => expression.Evaluate(inputs));
                Assert.IsInstanceOf<OverflowException>(error.GetBaseException());
            }
        }

        [Test]
        public static void CheckedCollectionsPreserveValidResults()
        {
            var variables = new Dictionary<string, object> { ["items"] = new[] { 4, 8 } };
            var expression = new Expression("([items] + 2) * 3 - 1", ExpressiveOptions.CheckedArithmetic);
            CollectionAssert.AreEqual(new[] { 17, 29 }, expression.Evaluate<object[]>(variables));
        }
    }
}
