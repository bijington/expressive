using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Returns the inverse tangent in radians.</summary>
    /// <syntax>Atan(ratio)</syntax>
    /// <argument name="ratio" type="Number">The input ratio.</argument>
    /// <returns>The angle in radians as a Double.</returns>
    /// <remarks>The result lies between −π/2 and π/2.</remarks>
    /// <example><code>Atan(0.5)</code><expected type="Double">0.46364760900080615</expected></example>
    /// <seealso cref="TanFunction"/>
    internal class AtanFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Atan";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            return EvaluationValue.From(Math.Atan(EvaluationValue.Evaluate(parameters[0], variables).AsDouble()));
        }

        #endregion
    }
}
