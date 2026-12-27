using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Returns the inverse cosine in radians.</summary>
    /// <syntax>Acos(ratio)</syntax>
    /// <argument name="ratio" type="Number">The input ratio.</argument>
    /// <returns>The angle in radians as a Double.</returns>
    /// <remarks>The ratio must be between −1 and 1 inclusive for a real result.</remarks>
    /// <example><code>Acos(0.5)</code><expected type="Double">1.0471975511965976</expected></example>
    /// <seealso cref="CosFunction"/>
    internal class AcosFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Acos";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            return EvaluationValue.From(Math.Acos(EvaluationValue.Evaluate(parameters[0], variables).AsDouble()));
        }

        #endregion
    }
}
