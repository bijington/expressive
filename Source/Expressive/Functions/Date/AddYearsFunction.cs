using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    internal sealed class AddYearsFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "AddYears";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var dateObject = EvaluationValue.Evaluate(parameters[0], variables);
            var yearsObject = EvaluationValue.Evaluate(parameters[1], variables);

            if (dateObject.IsNull || yearsObject.IsNull)
            {
                return default;
            }

            var date = dateObject.AsDateTime(context.CurrentCulture);
            var years = yearsObject.ToInt32(context.CurrentCulture);

            return EvaluationValue.From(date.AddYears(years));
        }

        #endregion
    }
}
