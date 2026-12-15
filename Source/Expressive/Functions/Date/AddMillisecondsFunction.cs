using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    internal sealed class AddMillisecondsFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "AddMilliseconds";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var dateObject = EvaluationValue.Evaluate(parameters[0], variables);
            var millisecondsObject = EvaluationValue.Evaluate(parameters[1], variables);

            if (dateObject.IsNull || millisecondsObject.IsNull)
            {
                return default;
            }

            var date = dateObject.AsDateTime(context.CurrentCulture);
            var milliseconds = millisecondsObject.AsDouble(context.CurrentCulture);

            return EvaluationValue.From(date.AddMilliseconds(milliseconds));
        }

        #endregion
    }
}
