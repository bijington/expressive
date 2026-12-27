using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Returns the cosine of an angle measured in radians.</summary>
    /// <syntax>Cos(radians)</syntax>
    /// <argument name="radians" type="Number">The angle in radians. Multiply degrees by PI() / 180 to convert.</argument>
    /// <returns>The trigonometric result as a Double.</returns>
    /// <example><code>Cos(PI() / 4)</code><expected type="Double">0.7071067811865476</expected></example>
    /// <seealso cref="AcosFunction"/>
    internal class CosFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Cos";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            return EvaluationValue.From(Math.Cos(EvaluationValue.Evaluate(parameters[0], variables).AsDouble()));
        }

        #endregion
    }
}
