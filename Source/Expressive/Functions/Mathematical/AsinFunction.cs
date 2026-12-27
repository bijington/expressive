using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Returns the inverse sine in radians.</summary>
    /// <syntax>Asin(ratio)</syntax>
    /// <argument name="ratio" type="Number">The input ratio.</argument>
    /// <returns>The angle in radians as a Double.</returns>
    /// <remarks>The ratio must be between −1 and 1 inclusive for a real result.</remarks>
    /// <example><code>Asin(0.5)</code><expected type="Double">0.5235987755982988</expected></example>
    /// <seealso cref="SinFunction"/>
    internal class AsinFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Asin";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            return EvaluationValue.From(Math.Asin(EvaluationValue.Evaluate(parameters[0], variables).AsDouble()));
        }

        #endregion
    }
}
