using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Conversion
{
    /// <summary>Converts a value to a base-10 decimal for calculations such as prices.</summary>
    /// <syntax>Decimal(value)</syntax>
    /// <argument name="value" type="Any">The value to convert.</argument>
    /// <returns>The converted Decimal, or null for a null input.</returns>
    /// <remarks>Number parsing uses the context culture. Null stays null.</remarks>
    /// <example><code>Decimal('19.95')</code><expected type="Decimal">19.95</expected></example>
    /// <seealso cref="DoubleFunction"/>
    /// <seealso cref="IntegerFunction"/>
    /// <seealso cref="LongFunction"/>
    internal sealed class DecimalFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Decimal";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            var value = EvaluationValue.Evaluate(parameters[0], variables);
            return value.IsNull ? value : EvaluationValue.From(value.AsDecimal(context.CurrentCulture));
        }

        #endregion
    }
}
