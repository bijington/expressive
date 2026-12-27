using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Expressive.Tests.Helpers
{
    public static class ByteOperandTests
    {
        [TestCase(TypeCode.Byte)]
        [TestCase(TypeCode.SByte)]
        [TestCase(TypeCode.Int16)]
        [TestCase(TypeCode.UInt16)]
        [TestCase(TypeCode.Int32)]
        [TestCase(TypeCode.UInt32)]
        [TestCase(TypeCode.Int64)]
        [TestCase(TypeCode.UInt64)]
        [TestCase(TypeCode.Single)]
        [TestCase(TypeCode.Double)]
        [TestCase(TypeCode.Decimal)]
        public static void ByteOnRightParticipatesInArithmetic(TypeCode type)
        {
            var inputs = new Dictionary<string, object>
            {
                ["left"] = Convert.ChangeType(7, type, CultureInfo.InvariantCulture),
                ["right"] = (byte)2
            };
            Assert.AreEqual(5, new Expression("[left] - [right]").Evaluate(inputs));
            Assert.AreEqual(14, new Expression("[left] * [right]").Evaluate(inputs));
            Assert.AreEqual(3.5, new Expression("[left] / [right]").Evaluate(inputs));
            Assert.AreEqual(1, new Expression("[left] % [right]").Evaluate(inputs));
        }
    }
}
