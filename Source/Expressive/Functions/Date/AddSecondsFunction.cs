using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    internal sealed class AddSecondsFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "AddSeconds";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var dateObject = EvaluationValue.Evaluate(parameters[0], variables);
            var secondsObject = EvaluationValue.Evaluate(parameters[1], variables);

            if (dateObject.IsNull || secondsObject.IsNull)
            {
                return default;
            }

            var date = dateObject.AsDateTime(context.CurrentCulture);
            var seconds = secondsObject.AsDouble(context.CurrentCulture);

            return EvaluationValue.From(date.AddSeconds(seconds));
        }

        #endregion
    }
}
