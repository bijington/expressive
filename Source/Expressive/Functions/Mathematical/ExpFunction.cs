using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Raises Euler’s number to the supplied power.</summary>
    /// <syntax>Exp(power)</syntax>
    /// <argument name="power" type="Number">The exponent applied to Euler’s number.</argument>
    /// <returns>The exponential of the input as a Double.</returns>
    /// <example><code>Exp(2)</code><expected type="Double">7.38905609893065</expected></example>
    /// <seealso cref="EFunction"/>
    /// <seealso cref="LogFunction"/>
    /// <seealso cref="Log10Function"/>
    /// <seealso cref="PowFunction"/>
    /// <seealso cref="SqrtFunction"/>
    internal class ExpFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Exp";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            return EvaluationValue.From(Math.Exp(EvaluationValue.Evaluate(parameters[0], variables).AsDouble()));
        }

        #endregion
    }
}
