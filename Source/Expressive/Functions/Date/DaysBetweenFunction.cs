using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    /// <summary>Measures the elapsed time from start to end in total days.</summary>
    /// <syntax>DaysBetween(start, end)</syntax>
    /// <argument name="start" type="DateTime">The starting date and time.</argument>
    /// <argument name="end" type="DateTime">The ending date and time.</argument>
    /// <returns>The signed interval as a Double, or null if either input is null.</returns>
    /// <remarks>The result can contain a fraction. Reversing the dates changes the sign.</remarks>
    /// <example><code>DaysBetween(#2024-02-28 12:00:00#, #2024-02-29 18:30:00#)</code><expected type="Double">1.2708333333333333</expected></example>
    /// <example><code>DaysBetween(#2024-03-01#, #2024-02-28#)</code><expected type="Double">-2</expected></example>
    /// <seealso cref="AddDaysFunction"/>
    /// <seealso cref="DayOfFunction"/>
    internal sealed class DaysBetweenFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "DaysBetween";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var startObject = EvaluationValue.Evaluate(parameters[0], variables);
            var endObject = EvaluationValue.Evaluate(parameters[1], variables);

            if (startObject.IsNull || endObject.IsNull)
            {
                return default;
            }

            var start = startObject.AsDateTime(context.CurrentCulture);
            var end = endObject.AsDateTime(context.CurrentCulture);

            return EvaluationValue.From((end - start).TotalDays);
        }

        #endregion
    }
}
