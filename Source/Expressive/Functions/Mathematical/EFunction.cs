using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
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
