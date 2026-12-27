using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Returns the magnitude of a number without its sign.</summary>
    /// <syntax>Abs(number)</syntax>
    /// <argument name="number" type="Number">The numeric value to process.</argument>
    /// <returns>The absolute value, preserving the input type for Int32, Int64, Decimal and Double.</returns>
    /// <example><code>Abs(-12)</code><expected type="Int32">12</expected></example>
    /// <seealso cref="SignFunction"/>
    internal class AbsFunction : TypedFunction
    {
        #region IFunction Members

        public override string Name
        {
            get
            {
                return "Abs";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            return EvaluationValue.Evaluate(parameters[0], variables).Abs();
        }

        #endregion
    }
}
