using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Raises the base to a power.</summary>
    /// <syntax>Pow(base, exponent)</syntax>
    /// <argument name="base" type="Number">The number to raise to the exponent.</argument>
    /// <argument name="exponent" type="Number">The power to which the base is raised.</argument>
    /// <returns>The result of raising the base to the exponent as a Double.</returns>
    /// <remarks>The ^ operator performs bitwise XOR. Use Pow for exponentiation.</remarks>
    /// <example><code>Pow(2, 8)</code><expected type="Double">256</expected></example>
    /// <example><code>Pow(2, -1)</code><expected type="Double">0.5</expected></example>
    /// <seealso cref="ExpFunction"/>
    /// <seealso cref="EFunction"/>
    /// <seealso cref="LogFunction"/>
    /// <seealso cref="Log10Function"/>
    /// <seealso cref="SqrtFunction"/>
    internal class PowFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Pow";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            return EvaluationValue.From(Math.Pow(EvaluationValue.Evaluate(parameters[0], variables).AsDouble(), EvaluationValue.Evaluate(parameters[1], variables).AsDouble()));
        }

        #endregion
    }
}
