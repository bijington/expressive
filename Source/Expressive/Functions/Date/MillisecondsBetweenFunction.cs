using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    /// <summary>Measures the elapsed time from start to end in total milliseconds.</summary>
    /// <syntax>MillisecondsBetween(start, end)</syntax>
    /// <argument name="start" type="DateTime">The starting date and time.</argument>
    /// <argument name="end" type="DateTime">The ending date and time.</argument>
    /// <returns>The signed interval as a Double, or null if either input is null.</returns>
    /// <remarks>The result can contain a fraction. Reversing the dates changes the sign.</remarks>
    /// <example><code>MillisecondsBetween(#2024-02-28 12:00:00#, #2024-02-29 18:30:00#)</code><expected type="Double">109800000</expected></example>
    /// <seealso cref="AddMillisecondsFunction"/>
    /// <seealso cref="MillisecondOfFunction"/>
    internal sealed class MillisecondsBetweenFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "MillisecondsBetween";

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

            return EvaluationValue.From((end - start).TotalMilliseconds);
        }

        #endregion
    }
}
