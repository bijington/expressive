using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Returns the nonnegative square root.</summary>
    /// <syntax>Sqrt(number)</syntax>
    /// <argument name="number" type="Number">The numeric value to process.</argument>
    /// <returns>The square root as a Double.</returns>
    /// <remarks>A negative input produces NaN.</remarks>
    /// <example><code>Sqrt(81)</code><expected type="Double">9</expected></example>
    /// <seealso cref="ExpFunction"/>
    /// <seealso cref="EFunction"/>
    /// <seealso cref="LogFunction"/>
    /// <seealso cref="Log10Function"/>
    /// <seealso cref="PowFunction"/>
    internal class SqrtFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Sqrt";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            return EvaluationValue.From(Math.Sqrt(EvaluationValue.Evaluate(parameters[0], variables).AsDouble()));
        }

        #endregion
    }
}
