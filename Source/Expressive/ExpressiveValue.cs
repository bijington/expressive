using Expressive.Expressions;
using System;

namespace Expressive
{
    /// <summary>A scalar expression value. The default value represents null.</summary>
    public readonly struct ExpressiveValue : IEquatable<ExpressiveValue>
    {
        internal EvaluationValue Value
        {
            get;
        }

        internal ExpressiveValue(EvaluationValue value) => this.Value = value;

        /// <summary>Gets whether this value represents null.</summary>
        public bool IsNull => this.Value.IsNull;

        /// <summary>Reads the value using the same cast rules as generic expression evaluation.</summary>
        public T Get<T>() => this.Value.Get<T>();

        /// <summary>Reads an exact scalar type without conversion. Null and mismatches return false and default.</summary>
        public bool TryGet<T>(out T value) => this.Value.TryGet(out value);

        /// <summary>Compares both the stored type and value.</summary>
        public bool Equals(ExpressiveValue other) => this.Value.SameValue(other.Value);

        /// <inheritdoc />
        public override bool Equals(object obj) => obj is ExpressiveValue other && this.Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => this.Value.ValueHashCode();

        /// <summary>Tests equality without converting numeric types.</summary>
        public static bool operator ==(ExpressiveValue left, ExpressiveValue right) => left.Equals(right);

        /// <summary>Tests inequality without converting numeric types.</summary>
        public static bool operator !=(ExpressiveValue left, ExpressiveValue right) => !left.Equals(right);

        /// <summary>Creates a value from a <see cref="bool"/>.</summary>
        public static ExpressiveValue FromBoolean(bool value) => new ExpressiveValue(EvaluationValue.From(value));

        /// <summary>Converts a <see cref="bool"/> to an expression value.</summary>
        public static implicit operator ExpressiveValue(bool value) => FromBoolean(value);

        /// <summary>Creates a value from a <see cref="int"/>.</summary>
        public static ExpressiveValue FromInt32(int value) => new ExpressiveValue(EvaluationValue.From(value));

        /// <summary>Converts a <see cref="int"/> to an expression value.</summary>
        public static implicit operator ExpressiveValue(int value) => FromInt32(value);

        /// <summary>Creates a value from a <see cref="long"/>.</summary>
        public static ExpressiveValue FromInt64(long value) => new ExpressiveValue(EvaluationValue.From(value));

        /// <summary>Converts a <see cref="long"/> to an expression value.</summary>
        public static implicit operator ExpressiveValue(long value) => FromInt64(value);

        /// <summary>Creates a value from a <see cref="double"/>.</summary>
        public static ExpressiveValue FromDouble(double value) => new ExpressiveValue(EvaluationValue.From(value));

        /// <summary>Converts a <see cref="double"/> to an expression value.</summary>
        public static implicit operator ExpressiveValue(double value) => FromDouble(value);

        /// <summary>Creates a value from a <see cref="decimal"/>.</summary>
        public static ExpressiveValue FromDecimal(decimal value) => new ExpressiveValue(EvaluationValue.From(value));

        /// <summary>Converts a <see cref="decimal"/> to an expression value.</summary>
        public static implicit operator ExpressiveValue(decimal value) => FromDecimal(value);

        /// <summary>Creates a date and time value.</summary>
        public static ExpressiveValue FromDateTime(DateTime value) => new ExpressiveValue(EvaluationValue.From(value));

        /// <summary>Converts a date and time to an expression value.</summary>
        public static implicit operator ExpressiveValue(DateTime value) => FromDateTime(value);

        /// <summary>Creates a value from a <see cref="string"/>.</summary>
        public static ExpressiveValue FromString(string value) => new ExpressiveValue(EvaluationValue.FromObject(value));

        /// <summary>Converts a <see cref="string"/> to an expression value.</summary>
        public static implicit operator ExpressiveValue(string value) => FromString(value);
    }
}
