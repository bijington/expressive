using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Logical
{
    internal class IfFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "If";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 3, 3);

            bool condition = EvaluationValue.Evaluate(parameters[0], variables).ToBoolean();

            return EvaluationValue.Evaluate(parameters[condition ? 1 : 2], variables);
        }

        #endregion
    }
}
