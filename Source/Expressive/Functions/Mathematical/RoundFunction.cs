using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Rounds a number to a specified number of decimal places.</summary>
    /// <syntax>Round(number, digits)</syntax>
    /// <argument name="number" type="Number">The value to round.</argument>
    /// <argument name="digits" type="Integer">The number of decimal places, from 0 to 15.</argument>
    /// <returns>The rounded value as a Double.</returns>
    /// <remarks>Midpoint ties go to the nearest even neighbour.</remarks>
    /// <example><code>Round(2.5, 0)</code><expected type="Double">2</expected></example>
    /// <example><code>Round(3.14159, 2)</code><expected type="Double">3.14</expected></example>
    /// <seealso cref="FloorFunction"/>
    /// <seealso cref="CeilingFunction"/>
    internal class RoundFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Round";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            return EvaluationValue.From(Math.Round(EvaluationValue.Evaluate(parameters[0], variables).AsDouble(), EvaluationValue.Evaluate(parameters[1], variables).ToInt32()));
        }

        #endregion
    }
}
