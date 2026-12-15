using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    internal sealed class AddDaysFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "AddDays";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var dateObject = EvaluationValue.Evaluate(parameters[0], variables);
            var daysObject = EvaluationValue.Evaluate(parameters[1], variables);

            if (dateObject.IsNull || daysObject.IsNull)
            {
                return default;
            }

            var date = dateObject.AsDateTime(context.CurrentCulture);
            var days = daysObject.AsDouble(context.CurrentCulture);

            return EvaluationValue.From(date.AddDays(days));
        }

        #endregion
    }
}
