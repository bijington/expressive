using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Returns the ratio of a circle’s circumference to its diameter.</summary>
    /// <syntax>PI()</syntax>
    /// <returns>The value of π as a Double.</returns>
    /// <remarks>Multiply degrees by PI() and divide by 180 to obtain radians.</remarks>
    /// <example><code>PI()</code><expected type="Double">3.141592653589793</expected></example>
    internal class PIFunction : TypedFunction
    {
        public override string Name
        {
            get
            {
                return "PI";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 0, 0);
            return EvaluationValue.From(Math.PI);
        }
    }
}
