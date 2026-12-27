using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Conversion
{
    /// <summary>Converts a value to a signed 32-bit integer.</summary>
    /// <syntax>Integer(value)</syntax>
    /// <argument name="value" type="Any">The value to convert.</argument>
    /// <returns>The converted Int32, or null for a null input.</returns>
    /// <remarks>For values outside the Int32 range, try Long. Use Truncate first to discard a fractional part.</remarks>
    /// <example><code>Integer('42')</code><expected type="Int32">42</expected></example>
    /// <example><code>Integer(null)</code><expected type="null">null</expected></example>
    /// <seealso cref="DecimalFunction"/>
    /// <seealso cref="DoubleFunction"/>
    /// <seealso cref="LongFunction"/>
    internal sealed class IntegerFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Integer";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            var value = EvaluationValue.Evaluate(parameters[0], variables);
            return value.IsNull ? value : EvaluationValue.From(value.ToInt32(context.CurrentCulture));
        }

        #endregion
    }
}
