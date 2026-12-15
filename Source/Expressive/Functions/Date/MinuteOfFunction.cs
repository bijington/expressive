using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    internal sealed class MinuteOfFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "MinuteOf";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            var dateObject = EvaluationValue.Evaluate(parameters[0], variables);

            if (dateObject.IsNull)
            {
                return default;
            }

            var date = dateObject.AsDateTime(context.CurrentCulture);

            return EvaluationValue.From(date.Minute);
        }

        #endregion
    }
}
