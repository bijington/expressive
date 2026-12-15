using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    internal class CosFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Cos";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            return EvaluationValue.From(Math.Cos(EvaluationValue.Evaluate(parameters[0], variables).AsDouble()));
        }

        #endregion
    }
}
