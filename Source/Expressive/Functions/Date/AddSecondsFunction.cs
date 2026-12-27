using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    /// <summary>Moves a date by the given number of seconds.</summary>
    /// <syntax>AddSeconds(date, seconds)</syntax>
    /// <argument name="date" type="DateTime">The date and time to use.</argument>
    /// <argument name="seconds" type="Number">The signed number of seconds to add.</argument>
    /// <returns>The adjusted DateTime, or null if either input is null.</returns>
    /// <remarks>Pass a negative amount to move backwards.</remarks>
    /// <example><code>AddSeconds(#2024-02-28 12:30:15#, 2)</code><expected type="DateTime">2024-02-28 12:30:17.000</expected></example>
    /// <seealso cref="SecondOfFunction"/>
    /// <seealso cref="SecondsBetweenFunction"/>
    internal sealed class AddSecondsFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "AddSeconds";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var dateObject = EvaluationValue.Evaluate(parameters[0], variables);
            var secondsObject = EvaluationValue.Evaluate(parameters[1], variables);

            if (dateObject.IsNull || secondsObject.IsNull)
            {
                return default;
            }

            var date = dateObject.AsDateTime(context.CurrentCulture);
            var seconds = secondsObject.AsDouble(context.CurrentCulture);

            return EvaluationValue.From(date.AddSeconds(seconds));
        }

        #endregion
    }
}
