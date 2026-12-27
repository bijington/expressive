using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Discards the fractional part without rounding away from zero.</summary>
    /// <syntax>Truncate(number)</syntax>
    /// <argument name="number" type="Number">The numeric value to process.</argument>
    /// <returns>The integral part of the input as a Double.</returns>
    /// <example><code>Truncate(-2.7)</code><expected type="Double">-2</expected></example>
    /// <seealso cref="FloorFunction"/>
    /// <seealso cref="CeilingFunction"/>
    /// <seealso cref="RoundFunction"/>
    internal class TruncateFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Truncate";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            return EvaluationValue.From(Math.Truncate(EvaluationValue.Evaluate(parameters[0], variables).AsDouble()));
        }

        #endregion
    }
}
