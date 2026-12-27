using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Returns the logarithm in the given base.</summary>
    /// <syntax>Log(number, base)</syntax>
    /// <argument name="number" type="Number">The positive input value.</argument>
    /// <argument name="base" type="Number">A positive logarithm base other than one.</argument>
    /// <returns>The logarithm in the specified base as a Double.</returns>
    /// <remarks>For a real finite result use a positive number and a positive base other than 1.</remarks>
    /// <example><code>Log(8, 2)</code><expected type="Double">3</expected></example>
    /// <seealso cref="ExpFunction"/>
    /// <seealso cref="EFunction"/>
    /// <seealso cref="Log10Function"/>
    /// <seealso cref="PowFunction"/>
    /// <seealso cref="SqrtFunction"/>
    internal class LogFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Log";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            return EvaluationValue.From(Math.Log(EvaluationValue.Evaluate(parameters[0], variables).AsDouble(), EvaluationValue.Evaluate(parameters[1], variables).AsDouble()));
        }

        #endregion
    }
}
