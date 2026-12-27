using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    /// <summary>Moves a date by the given number of months.</summary>
    /// <syntax>AddMonths(date, months)</syntax>
    /// <argument name="date" type="DateTime">The date and time to use.</argument>
    /// <argument name="months" type="Integer">The signed number of whole months to add.</argument>
    /// <returns>The adjusted DateTime, or null if either input is null.</returns>
    /// <remarks>Pass a negative amount to move backwards.</remarks>
    /// <example><code>AddMonths(#2024-02-28 12:30:15#, 2)</code><expected type="DateTime">2024-04-28 12:30:15.000</expected></example>
    /// <example><code>AddMonths(#2024-01-31#, 1)</code><expected type="DateTime">2024-02-29 00:00:00.000</expected></example>
    /// <seealso cref="MonthOfFunction"/>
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
