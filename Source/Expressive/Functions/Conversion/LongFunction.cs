using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Conversion
{
    /// <summary>Converts a value to a signed 64-bit integer.</summary>
    /// <syntax>Long(value)</syntax>
    /// <argument name="value" type="Any">The value to convert.</argument>
    /// <returns>The converted Int64, or null for a null input.</returns>
    /// <example><code>Long('3000000000')</code><expected type="Int64">3000000000</expected></example>
    /// <seealso cref="DecimalFunction"/>
    /// <seealso cref="DoubleFunction"/>
    /// <seealso cref="IntegerFunction"/>
    internal sealed class LongFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Long";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            var value = EvaluationValue.Evaluate(parameters[0], variables);
            return value.IsNull ? value : EvaluationValue.From(value.ToInt64(context.CurrentCulture));
        }

        #endregion
    }
}
