using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.String
{
    internal class EndsWithFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "EndsWith";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var text = EvaluationValue.Evaluate(parameters[0], variables).Get<string>();
            var value = EvaluationValue.Evaluate(parameters[1], variables).Get<string>();

            if (value is null)
            {
                return EvaluationValue.From(false);
            }

            return EvaluationValue.From(text?.EndsWith(value, context.EqualityStringComparison) == true);
        }

        #endregion
    }
}
