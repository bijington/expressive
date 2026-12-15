using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    internal class AbsFunction : TypedFunction
    {
        #region IFunction Members

        public override string Name
        {
            get
            {
                return "Abs";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            return EvaluationValue.Evaluate(parameters[0], variables).Abs();
        }

        #endregion
    }
}
