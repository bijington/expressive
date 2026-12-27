using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    /// <summary>Moves a date by the given number of hours.</summary>
    /// <syntax>AddHours(date, hours)</syntax>
    /// <argument name="date" type="DateTime">The date and time to use.</argument>
    /// <argument name="hours" type="Number">The signed number of hours to add.</argument>
    /// <returns>The adjusted DateTime, or null if either input is null.</returns>
    /// <remarks>Pass a negative amount to move backwards.</remarks>
    /// <example><code>AddHours(#2024-02-28 12:30:15#, 2)</code><expected type="DateTime">2024-02-28 14:30:15.000</expected></example>
    /// <seealso cref="HourOfFunction"/>
    /// <seealso cref="HoursBetweenFunction"/>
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
