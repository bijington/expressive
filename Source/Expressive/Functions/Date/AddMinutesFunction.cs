using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    internal sealed class AddMinutesFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "AddMinutes";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var dateObject = EvaluationValue.Evaluate(parameters[0], variables);
            var minutesObject = EvaluationValue.Evaluate(parameters[1], variables);

            if (dateObject.IsNull || minutesObject.IsNull)
            {
                return default;
            }

            var date = dateObject.AsDateTime(context.CurrentCulture);
            var minutes = minutesObject.AsDouble(context.CurrentCulture);

            return EvaluationValue.From(date.AddMinutes(minutes));
        }

        #endregion
    }
}
