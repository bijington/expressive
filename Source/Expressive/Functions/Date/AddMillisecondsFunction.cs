using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    /// <summary>Moves a date by the given number of milliseconds.</summary>
    /// <syntax>AddMilliseconds(date, milliseconds)</syntax>
    /// <argument name="date" type="DateTime">The date and time to use.</argument>
    /// <argument name="milliseconds" type="Number">The signed number of milliseconds to add.</argument>
    /// <returns>The adjusted DateTime, or null if either input is null.</returns>
    /// <remarks>Pass a negative amount to move backwards.</remarks>
    /// <example><code>AddMilliseconds(#2024-02-28 12:30:15#, 2)</code><expected type="DateTime">2024-02-28 12:30:15.002</expected></example>
    /// <seealso cref="MillisecondOfFunction"/>
    /// <seealso cref="MillisecondsBetweenFunction"/>
    internal sealed class AddMillisecondsFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "AddMilliseconds";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var dateObject = EvaluationValue.Evaluate(parameters[0], variables);
            var millisecondsObject = EvaluationValue.Evaluate(parameters[1], variables);

            if (dateObject.IsNull || millisecondsObject.IsNull)
            {
                return default;
            }

            var date = dateObject.AsDateTime(context.CurrentCulture);
            var milliseconds = millisecondsObject.AsDouble(context.CurrentCulture);

            return EvaluationValue.From(date.AddMilliseconds(milliseconds));
        }

        #endregion
    }
}
