using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Returns the tangent of an angle measured in radians.</summary>
    /// <syntax>Tan(radians)</syntax>
    /// <argument name="radians" type="Number">The angle in radians. Multiply degrees by PI() / 180 to convert.</argument>
    /// <returns>The trigonometric result as a Double.</returns>
    /// <example><code>Tan(PI() / 4)</code><expected type="Double">0.9999999999999999</expected></example>
    /// <seealso cref="AtanFunction"/>
    internal class TanFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Tan";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            return EvaluationValue.From(Math.Tan(EvaluationValue.Evaluate(parameters[0], variables).AsDouble()));
        }

        #endregion
    }
}
