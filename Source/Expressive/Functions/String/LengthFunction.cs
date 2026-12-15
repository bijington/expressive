using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.String
{
    internal class LengthFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Length";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            var value = EvaluationValue.Evaluate(parameters[0], variables);
            return value.IsNull ? default : EvaluationValue.From(value.Format().Length);
        }

        #endregion
    }
}
