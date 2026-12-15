using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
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
