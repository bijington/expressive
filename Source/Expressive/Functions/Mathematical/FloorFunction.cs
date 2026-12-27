using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Rounds toward negative infinity.</summary>
    /// <syntax>Floor(number)</syntax>
    /// <argument name="number" type="Number">The numeric value to process.</argument>
    /// <returns>The largest integer less than or equal to the input, as a Double.</returns>
    /// <remarks>Compare with Truncate, which moves toward zero.</remarks>
    /// <example><code>Floor(-2.7)</code><expected type="Double">-3</expected></example>
    /// <seealso cref="CeilingFunction"/>
    /// <seealso cref="TruncateFunction"/>
    /// <seealso cref="RoundFunction"/>
    internal class FloorFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Floor";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            return EvaluationValue.From(Math.Floor(EvaluationValue.Evaluate(parameters[0], variables).AsDouble()));
        }

        #endregion
    }
}
