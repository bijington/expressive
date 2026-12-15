using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    internal sealed class AddHoursFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "AddHours";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var dateObject = EvaluationValue.Evaluate(parameters[0], variables);
            var hoursObject = EvaluationValue.Evaluate(parameters[1], variables);

            if (dateObject.IsNull || hoursObject.IsNull)
            {
                return default;
            }

            var date = dateObject.AsDateTime(context.CurrentCulture);
            var hours = hoursObject.AsDouble(context.CurrentCulture);

            return EvaluationValue.From(date.AddHours(hours));
        }

        #endregion
    }
}
