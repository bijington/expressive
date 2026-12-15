using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    internal sealed class AddMonthsFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "AddMonths";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var dateObject = EvaluationValue.Evaluate(parameters[0], variables);
            var monthsObject = EvaluationValue.Evaluate(parameters[1], variables);

            if (dateObject.IsNull || monthsObject.IsNull)
            {
                return default;
            }

            var date = dateObject.AsDateTime(context.CurrentCulture);
            var months = monthsObject.ToInt32(context.CurrentCulture);

            return EvaluationValue.From(date.AddMonths(months));
        }

        #endregion
    }
}
