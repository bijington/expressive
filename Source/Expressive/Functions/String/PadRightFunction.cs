using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.String
{
    internal class PadRightFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "PadRight";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 3, 3);

            var value = EvaluationValue.Evaluate(parameters[0], variables);
            var length = EvaluationValue.Evaluate(parameters[1], variables);
            if (value.IsNull || length.IsNull)
            {
                return default;
            }

            var text = value.Format();
            var width = length.ToInt32();
            var padding = EvaluationValue.Evaluate(parameters[2], variables).Reference;
            var character = padding is char c ? c : padding is string s ? s[0] : ' ';
            return EvaluationValue.FromObject(text.PadRight(width, character));
        }

        #endregion
    }
}
