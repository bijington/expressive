using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    internal class AtanFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Atan";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            return EvaluationValue.From(Math.Atan(EvaluationValue.Evaluate(parameters[0], variables).AsDouble()));
        }

        #endregion
    }
}
