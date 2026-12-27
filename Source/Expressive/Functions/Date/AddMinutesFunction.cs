using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    /// <summary>Moves a date by the given number of minutes.</summary>
    /// <syntax>AddMinutes(date, minutes)</syntax>
    /// <argument name="date" type="DateTime">The date and time to use.</argument>
    /// <argument name="minutes" type="Number">The signed number of minutes to add.</argument>
    /// <returns>The adjusted DateTime, or null if either input is null.</returns>
    /// <remarks>Pass a negative amount to move backwards.</remarks>
    /// <example><code>AddMinutes(#2024-02-28 12:30:15#, 2)</code><expected type="DateTime">2024-02-28 12:32:15.000</expected></example>
    /// <seealso cref="MinuteOfFunction"/>
    /// <seealso cref="MinutesBetweenFunction"/>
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
