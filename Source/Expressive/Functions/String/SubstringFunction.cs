using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.String
{
    internal class SubstringFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Substring";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 3, 3);

            var value = EvaluationValue.Evaluate(parameters[0], variables);
            if (value.IsNull)
            {
                return default;
            }

            var text = value.Format();
            var start = EvaluationValue.Evaluate(parameters[1], variables).Get<int>();
            var length = EvaluationValue.Evaluate(parameters[2], variables).Get<int>();
            return EvaluationValue.FromObject(text?.Substring(start, length));
        }

        #endregion
    }
}
