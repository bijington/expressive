using Expressive.Helpers;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Expressive.Expressions
{
    internal interface ITypedExpression : IExpression
    {
        EvaluationValue EvaluateValue(IDictionary<string, object> variables);
    }

    // Only the primitive payload overlaps. Managed references always occupy a separate field.
    internal readonly struct EvaluationValue
    {
        [StructLayout(LayoutKind.Explicit)]
        private struct Payload
        {
            [FieldOffset(0)] internal long Integer;
            [FieldOffset(0)] internal DateTime Date;
            [FieldOffset(0)] internal double Floating;
            [FieldOffset(0)] internal decimal DecimalValue;
        }

        private enum Kind
        {
            Other, Date, Boolean, Int32, Int64, Double, Decimal
        }

        private readonly Kind kind;
        private readonly Payload data;
        private readonly object original;

        private EvaluationValue(Kind kind, Payload data, object original = null)
        {
            this.kind = kind;
            this.data = data;
            this.original = original;
        }

        internal static EvaluationValue From(DateTime value) => new EvaluationValue(Kind.Date, new Payload { Date = value });
        internal static EvaluationValue From(int value) => new EvaluationValue(Kind.Int32, new Payload { Integer = value });
        internal static EvaluationValue From(long value) => new EvaluationValue(Kind.Int64, new Payload { Integer = value });
        internal static EvaluationValue From(bool value) => new EvaluationValue(Kind.Boolean, new Payload { Integer = value ? 1 : 0 });
        internal static EvaluationValue From(double value) => new EvaluationValue(Kind.Double, new Payload { Floating = value });
        internal static EvaluationValue From(decimal value) => new EvaluationValue(Kind.Decimal, new Payload { DecimalValue = value });

        internal static EvaluationValue FromObject(object value)
        {
            // Retain the original box for object callers, including variables and constants.
            switch (value)
            {
                case DateTime date:
                    return new EvaluationValue(Kind.Date, new Payload { Date = date }, value);
                case int i:
                    return new EvaluationValue(Kind.Int32, new Payload { Integer = i }, value);
                case long l:
                    return new EvaluationValue(Kind.Int64, new Payload { Integer = l }, value);
                case double d:
                    return new EvaluationValue(Kind.Double, new Payload { Floating = d }, value);
                case decimal m:
                    return new EvaluationValue(Kind.Decimal, new Payload { DecimalValue = m }, value);
                case bool b:
                    return new EvaluationValue(Kind.Boolean, new Payload { Integer = b ? 1 : 0 }, value);
                default:
                    return new EvaluationValue(Kind.Other, default, value);
            }
        }

        internal static EvaluationValue Evaluate(IExpression node, IDictionary<string, object> variables)
        {
            // Binary chains dominate recursive dispatch. Call their shared implementation directly.
            if (node is Binary.TypedBinaryExpression binary)
            {
                return binary.EvaluateValue(variables);
            }

            if (node is ITypedExpression typed)
            {
                return typed.EvaluateValue(variables);
            }

            return FromObject(node?.Evaluate(TypedVariables.ForExtension(variables)));
        }

        internal object ToObject()
        {
            if (this.original != null)
            {
                return this.original;
            }

            switch (this.kind)
            {
                case Kind.Date:
                    return this.data.Date;
                case Kind.Int32:
                    return (int)this.data.Integer;
                case Kind.Int64:
                    return this.data.Integer;
                case Kind.Double:
                    return this.data.Floating;
                case Kind.Decimal:
                    return this.data.DecimalValue;
                case Kind.Boolean:
                    return this.data.Integer != 0;
                default:
                    return null;
            }
        }

        // Bind once per closed type so even older JITs need no (T)(object) round trip.
        internal bool TryGet<T>(out T value)
        {
            if ((this.kind == Kind.Int32 && typeof(T) == typeof(int)) ||
                (this.kind == Kind.Int64 && typeof(T) == typeof(long)) ||
                (this.kind == Kind.Decimal && typeof(T) == typeof(decimal)) ||
                (this.kind == Kind.Double && typeof(T) == typeof(double)) ||
                (this.kind == Kind.Boolean && typeof(T) == typeof(bool)) ||
                (this.kind == Kind.Date && typeof(T) == typeof(DateTime)) ||
                (this.kind == Kind.Other && typeof(T) == typeof(string) && this.original is string))
            {
                value = this.Get<T>();
                return true;
            }

            value = default;
            return false;
        }

        internal T Get<T>() => Reader<T>.Read(this);

        private static class Reader<T>
        {
            internal static readonly Func<EvaluationValue, T> Read = Create();

            private static Func<EvaluationValue, T> Create()
            {
                if (typeof(T) == typeof(ExpressiveValue))
                {
                    return Bind<ExpressiveValue>(v => new ExpressiveValue(v));
                }

                if (typeof(T) == typeof(DateTime))
                {
                    return Bind<DateTime>(v => v.kind == Kind.Date ? v.data.Date : (DateTime)v.ToObject());
                }

                if (typeof(T) == typeof(int))
                {
                    return Bind<int>(v => v.kind == Kind.Int32 ? (int)v.data.Integer : (int)v.ToObject());
                }

                if (typeof(T) == typeof(long))
                {
                    return Bind<long>(v => v.kind == Kind.Int64 ? v.data.Integer : (long)v.ToObject());
                }

                if (typeof(T) == typeof(double))
                {
                    return Bind<double>(v => v.kind == Kind.Double ? v.data.Floating : (double)v.ToObject());
                }

                if (typeof(T) == typeof(decimal))
                {
                    return Bind<decimal>(v => v.kind == Kind.Decimal ? v.data.DecimalValue : (decimal)v.ToObject());
                }

                if (typeof(T) == typeof(bool))
                {
                    return Bind<bool>(v => v.kind == Kind.Boolean ? v.data.Integer != 0 : (bool)v.ToObject());
                }

                return v => (T)v.ToObject();
            }

            private static Func<EvaluationValue, T> Bind<TResult>(Func<EvaluationValue, TResult> reader) =>
                (Func<EvaluationValue, T>)(object)reader;
        }

        internal bool SameValue(EvaluationValue other)
        {
            if (this.kind != other.kind)
            {
                return false;
            }

            switch (this.kind)
            {
                case Kind.Date:
                    return this.data.Date == other.data.Date;
                case Kind.Other:
                    return object.Equals(this.original, other.original);
                case Kind.Double:
                    return this.data.Floating.Equals(other.data.Floating);
                case Kind.Decimal:
                    return this.data.DecimalValue == other.data.DecimalValue;
                default:
                    return this.data.Integer == other.data.Integer;
            }
        }

        internal int ValueHashCode()
        {
            switch (this.kind)
            {
                case Kind.Date:
                    return this.data.Date.GetHashCode();
                case Kind.Other:
                    return this.original?.GetHashCode() ?? 0;
                case Kind.Double:
                    return this.data.Floating.GetHashCode();
                case Kind.Decimal:
                    return this.data.DecimalValue.GetHashCode();
                default:
                    return this.data.Integer.GetHashCode();
            }
        }

        internal bool IsNull => this.kind == Kind.Other && this.original is null;
        internal System.Collections.IEnumerable Enumerable => this.original as System.Collections.IEnumerable;
        internal System.Collections.ICollection Collection => this.original as System.Collections.ICollection;
        internal bool IsCollection => this.Collection != null;
        internal bool IsInt32 => this.kind == Kind.Int32;
        internal bool IsDouble => this.kind == Kind.Double;
        internal bool IsDecimal => this.kind == Kind.Decimal;
        internal bool IsNumeric => this.kind >= Kind.Int32;

        internal object Reference => this.original;

        // Scalar IndexOf uses IComparable semantics, including type mismatches.
        internal bool MatchesExact(EvaluationValue other)
        {
            if (this.kind != Kind.Other && this.kind == other.kind)
            {
                return this.SameValue(other);
            }

            return ((IComparable)this.ToObject()).CompareTo(other.ToObject()) == 0;
        }

        internal string Text => this.original as string;

        internal DateTime AsDateTime(IFormatProvider provider) =>
            this.kind == Kind.Date ? this.data.Date : Convert.ToDateTime(this.ToObject(), provider);

        internal string Format(string format = null, IFormatProvider provider = null)
        {
            // Preserve composite formatting rules for braces and custom formatters.
            if (format != null && (format.Contains("{") || format.Contains("}") ||
                provider?.GetFormat(typeof(ICustomFormatter)) != null))
            {
                return string.Format(provider, $"{{0:{format}}}", this.ToObject());
            }

            switch (this.kind)
            {
                case Kind.Date:
                    return this.data.Date.ToString(format, provider);
                case Kind.Int32:
                    return ((int)this.data.Integer).ToString(format, provider);
                case Kind.Int64:
                    return this.data.Integer.ToString(format, provider);
                case Kind.Double:
                    return this.data.Floating.ToString(format, provider);
                case Kind.Decimal:
                    return this.data.DecimalValue.ToString(format, provider);
                case Kind.Boolean:
                    return (this.data.Integer != 0).ToString();
                default:
                    return format == null ? this.original?.ToString() :
                    string.Format(provider, $"{{0:{format}}}", this.original);
            }
        }

        internal bool ToBoolean()
        {
            switch (this.kind)
            {
                case Kind.Date:
                    throw new InvalidCastException();
                case Kind.Other:
                    return Convert.ToBoolean(this.original);
                case Kind.Decimal:
                    return this.data.DecimalValue != 0;
                case Kind.Double:
                    return this.data.Floating != 0;
                default:
                    return this.data.Integer != 0;
            }
        }

        internal EvaluationValue Abs()
        {
            switch (this.kind)
            {
                case Kind.Int32:
                    return From(Math.Abs((int)this.data.Integer));
                case Kind.Int64:
                    return From(Math.Abs(this.data.Integer));
                case Kind.Double:
                    return From(Math.Abs(this.data.Floating));
                case Kind.Decimal:
                    return From(Math.Abs(this.data.DecimalValue));
                default:
                    switch (TypeHelper.GetTypeCode(this.original))
                    {
                        case TypeCode.Int16:
                        case TypeCode.UInt16:
                            return FromObject(Math.Abs(Convert.ToInt16(this.original)));
                        case TypeCode.Int32:
                        case TypeCode.UInt32:
                            return From(Math.Abs(Convert.ToInt32(this.original)));
                        case TypeCode.Int64:
                            return From(Math.Abs(Convert.ToInt64(this.original)));
                        case TypeCode.SByte:
                            return FromObject(Math.Abs(Convert.ToSByte(this.original)));
                        case TypeCode.Single:
                            return FromObject(Math.Abs(Convert.ToSingle(this.original)));
                        default:
                            return default;
                    }
            }
        }

        internal ushort ToUInt16()
        {
            switch (this.kind)
            {
                case Kind.Date:
                    throw new InvalidCastException();
                case Kind.Other:
                    return Convert.ToUInt16(this.original);
                case Kind.Double:
                    return Convert.ToUInt16(this.data.Floating);
                case Kind.Decimal:
                    return Convert.ToUInt16(this.data.DecimalValue);
                default:
                    return Convert.ToUInt16(this.data.Integer);
            }
        }

        internal int ToInt32(IFormatProvider provider = null)
        {
            switch (this.kind)
            {
                case Kind.Date:
                    throw new InvalidCastException();
                case Kind.Other:
                    return Convert.ToInt32(this.original, provider);
                case Kind.Double:
                    return Convert.ToInt32(this.data.Floating);
                case Kind.Decimal:
                    return Convert.ToInt32(this.data.DecimalValue);
                default:
                    return Convert.ToInt32(this.data.Integer);
            }
        }

        internal long ToInt64(IFormatProvider provider = null)
        {
            switch (this.kind)
            {
                case Kind.Date:
                    throw new InvalidCastException();
                case Kind.Other:
                    return Convert.ToInt64(this.original, provider);
                case Kind.Double:
                    return Convert.ToInt64(this.data.Floating);
                case Kind.Decimal:
                    return Convert.ToInt64(this.data.DecimalValue);
                default:
                    return Convert.ToInt64(this.data.Integer);
            }
        }

        internal double AsDouble(IFormatProvider provider = null)
        {
            switch (this.kind)
            {
                case Kind.Date:
                    throw new InvalidCastException();
                case Kind.Other:
                    return Convert.ToDouble(this.original, provider);
                case Kind.Double:
                    return this.data.Floating;
                case Kind.Decimal:
                    return Convert.ToDouble(this.data.DecimalValue);
                default:
                    return this.data.Integer;
            }
        }

        internal decimal AsDecimal(IFormatProvider provider = null) =>
            this.kind == Kind.Date ? throw new InvalidCastException() :
            this.kind == Kind.Other ? Convert.ToDecimal(this.original, provider) :
            this.kind == Kind.Decimal ? this.data.DecimalValue :
            this.kind == Kind.Double ? Convert.ToDecimal(this.data.Floating) : this.data.Integer;

        internal int Compare(EvaluationValue right, Context context)
        {
            if (this.IsNull)
            {
                return right.IsNull ? 0 : -1;
            }

            if (right.IsNull)
            {
                return 1;
            }

            if (this.kind == Kind.Date && right.kind == Kind.Date)
            {
                return this.data.Date.CompareTo(right.data.Date);
            }

            // Boolean converts to zero or one when compared with a number.
            if (this.kind >= Kind.Boolean && right.kind >= Kind.Boolean)
            {
                if (this.kind == Kind.Decimal || right.kind == Kind.Decimal)
                {
                    try
                    {
                        return this.AsDecimal().CompareTo(right.AsDecimal());
                    }
                    catch (OverflowException)
                    {
                        // Use the original comparison rules for NaN, infinity and out-of-range doubles.
                        return Comparison.CompareUsingMostPreciseType(this.ToObject(), right.ToObject(), context);
                    }
                }
                else if (this.kind == Kind.Double || right.kind == Kind.Double)
                {
                    return this.AsDouble().CompareTo(right.AsDouble());
                }
                else
                {
                    return this.data.Integer.CompareTo(right.data.Integer);
                }
            }
            return Comparison.CompareUsingMostPreciseType(this.ToObject(), right.ToObject(), context);
        }

        internal enum Operation
        {
            Add, Subtract, Multiply, Divide, Modulus
        }

        // Called only for two supported numeric values. Integral division promotes to double.
        internal EvaluationValue Calculate(Operation operation, EvaluationValue right, bool checkOverflow = false)
        {
            if (this.kind == Kind.Int32 && right.kind == Kind.Int32)
            {
                int x = (int)this.data.Integer, y = (int)right.data.Integer;
                switch (operation)
                {
                    case Operation.Add:
                        return From(checkOverflow ? checked(x + y) : x + y);
                    case Operation.Subtract:
                        return From(checkOverflow ? checked(x - y) : x - y);
                    case Operation.Multiply:
                        return From(checkOverflow ? checked(x * y) : x * y);
                    case Operation.Divide:
                        return From((double)x / y);
                    default:
                        return From(x % y);
                }
            }

            if (this.kind == Kind.Double && double.IsNaN(this.data.Floating))
            {
                return this;
            }

            if (right.kind == Kind.Double && double.IsNaN(right.data.Floating))
            {
                return right;
            }

            if (this.kind == Kind.Decimal || right.kind == Kind.Decimal)
            {
                var a = this.AsDecimal();
                var b = right.AsDecimal();
                switch (operation)
                {
                    case Operation.Add:
                        return From(a + b);
                    case Operation.Subtract:
                        return From(a - b);
                    case Operation.Multiply:
                        return From(a * b);
                    case Operation.Divide:
                        return From(a / b);
                    default:
                        return From(a % b);
                }
            }
            if (this.kind == Kind.Double || right.kind == Kind.Double || operation == Operation.Divide)
            {
                var a = this.AsDouble();
                var b = right.AsDouble();
                switch (operation)
                {
                    case Operation.Add:
                        return From(a + b);
                    case Operation.Subtract:
                        return From(a - b);
                    case Operation.Multiply:
                        return From(a * b);
                    case Operation.Divide:
                        return From(a / b);
                    default:
                        return From(a % b);
                }
            }
            long lhs = this.data.Integer, rhs = right.data.Integer;
            switch (operation)
            {
                case Operation.Add:
                    return From(checkOverflow ? checked(lhs + rhs) : lhs + rhs);
                case Operation.Subtract:
                    return From(checkOverflow ? checked(lhs - rhs) : lhs - rhs);
                case Operation.Multiply:
                    return From(checkOverflow ? checked(lhs * rhs) : lhs * rhs);
                default:
                    return From(lhs % rhs);
            }
        }
    }
}
