using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Returns the base-10 logarithm.</summary>
    /// <syntax>Log10(number)</syntax>
    /// <argument name="number" type="Number">The numeric value to process.</argument>
    /// <returns>The base-10 logarithm as a Double.</returns>
    /// <example><code>Log10(1000)</code><expected type="Double">3</expected></example>
    /// <seealso cref="ExpFunction"/>
    /// <seealso cref="EFunction"/>
    /// <seealso cref="LogFunction"/>
    /// <seealso cref="PowFunction"/>
    /// <seealso cref="SqrtFunction"/>
    internal class Log10Function : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Log10";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            return EvaluationValue.From(Math.Log10(EvaluationValue.Evaluate(parameters[0], variables).AsDouble()));
        }

        #endregion
    }
}
