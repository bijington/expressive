using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Subtracts the divisor multiplied by the nearest integer quotient, resolving ties to even.</summary>
    /// <syntax>IEEERemainder(dividend, divisor)</syntax>
    /// <argument name="dividend" type="Number">The number being divided.</argument>
    /// <argument name="divisor" type="Number">The number to divide by.</argument>
    /// <returns>The IEEE 754 remainder as a Double.</returns>
    /// <remarks>Compare with 7 % 2. The two operations use different rounding rules.</remarks>
    /// <example><code>IEEERemainder(7, 2)</code><expected type="Double">-1</expected></example>
    internal class IEEERemainderFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "IEEERemainder";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            return EvaluationValue.From(Math.IEEERemainder(EvaluationValue.Evaluate(parameters[0], variables).AsDouble(), EvaluationValue.Evaluate(parameters[1], variables).AsDouble()));
        }

        #endregion
    }
}
