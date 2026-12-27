using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    /// <summary>Moves a date by the given number of days.</summary>
    /// <syntax>AddDays(date, days)</syntax>
    /// <argument name="date" type="DateTime">The date and time to use.</argument>
    /// <argument name="days" type="Number">The signed number of days to add.</argument>
    /// <returns>The adjusted DateTime, or null if either input is null.</returns>
    /// <remarks>Pass a negative amount to move backwards.</remarks>
    /// <example><code>AddDays(#2024-02-28 12:30:15#, 2)</code><expected type="DateTime">2024-03-01 12:30:15.000</expected></example>
    /// <seealso cref="DayOfFunction"/>
    /// <seealso cref="DaysBetweenFunction"/>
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
