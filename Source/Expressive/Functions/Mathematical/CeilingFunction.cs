using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Rounds toward positive infinity.</summary>
    /// <syntax>Ceiling(number)</syntax>
    /// <argument name="number" type="Number">The numeric value to process.</argument>
    /// <returns>The smallest integer greater than or equal to the input, as a Decimal for decimal inputs and a Double otherwise.</returns>
    /// <remarks>For negative numbers this moves toward zero.</remarks>
    /// <example><code>Ceiling(-2.7)</code><expected type="Decimal">-2</expected></example>
    /// <seealso cref="FloorFunction"/>
    /// <seealso cref="TruncateFunction"/>
    /// <seealso cref="RoundFunction"/>
    internal class CeilingFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Ceiling";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            var value = EvaluationValue.Evaluate(parameters[0], variables);
            return value.IsDecimal
                ? EvaluationValue.From(Math.Ceiling(value.AsDecimal()))
                : EvaluationValue.From(Math.Ceiling(value.AsDouble()));
        }

        #endregion
    }
}
