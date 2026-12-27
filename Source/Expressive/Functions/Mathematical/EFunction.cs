using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Returns Euler’s number, the base of the natural logarithm.</summary>
    /// <syntax>E()</syntax>
    /// <returns>Euler’s number as a Double.</returns>
    /// <remarks>Call E with empty parentheses. Use Log(value, E()) for the natural logarithm.</remarks>
    /// <example><code>E()</code><expected type="Double">2.718281828459045</expected></example>
    /// <seealso cref="ExpFunction"/>
    /// <seealso cref="LogFunction"/>
    /// <seealso cref="Log10Function"/>
    /// <seealso cref="PowFunction"/>
    /// <seealso cref="SqrtFunction"/>
    internal class EFunction : TypedFunction
    {
        public override string Name
        {
            get
            {
                return "E";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 0, 0);
            return EvaluationValue.From(Math.E);
        }
    }
}
