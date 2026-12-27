using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Conversion
{
    /// <summary>Converts a value to a double-precision floating-point number.</summary>
    /// <syntax>Double(value)</syntax>
    /// <argument name="value" type="Any">The value to convert.</argument>
    /// <returns>The converted Double, or null for a null input.</returns>
    /// <remarks>Use Decimal for decimal arithmetic when binary rounding matters.</remarks>
    /// <example><code>Double('2.5')</code><expected type="Double">2.5</expected></example>
    /// <seealso cref="DecimalFunction"/>
    /// <seealso cref="IntegerFunction"/>
    /// <seealso cref="LongFunction"/>
    internal sealed class DoubleFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Double";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            var value = EvaluationValue.Evaluate(parameters[0], variables);
            return value.IsNull ? value : EvaluationValue.From(value.AsDouble(context.CurrentCulture));
        }

        #endregion
    }
}
