using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Statistical
{
    /// <summary>Returns the arithmetic mean using the same calculation as Mean.</summary>
    /// <syntax>Average(value, ...)</syntax>
    /// <argument name="value" type="Number or collection" repeatable="true">A numeric value or collection of numbers to include.</argument>
    /// <returns>The arithmetic mean as a Double, or NaN when there are no non-null values.</returns>
    /// <remarks>Null observations do not contribute to the sum or count.</remarks>
    /// <example><code>Average(2, 4, 9)</code><expected type="Double">5</expected></example>
    /// <example><code>Average(1, null, 3)</code><expected type="Double">2</expected></example>
    /// <seealso cref="MeanFunction"/>
    /// <seealso cref="MedianFunction"/>
    /// <seealso cref="ModeFunction"/>
    internal class AverageFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Average";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 1);

            return MeanFunction.Mean(parameters, variables, context);
        }

        #endregion
    }
}
