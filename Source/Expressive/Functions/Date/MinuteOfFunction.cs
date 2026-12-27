using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    /// <summary>Extracts the minute component of a date and time.</summary>
    /// <syntax>MinuteOf(date)</syntax>
    /// <argument name="date" type="DateTime">The date and time to use.</argument>
    /// <returns>The minute as an Int32, or null for a null date.</returns>
    /// <remarks>This returns one calendar or clock component. It does not measure elapsed time.</remarks>
    /// <example><code>MinuteOf(#2024-02-28 12:30:15.123#)</code><expected type="Int32">30</expected></example>
    /// <seealso cref="AddMinutesFunction"/>
    /// <seealso cref="MinutesBetweenFunction"/>
    internal sealed class MinuteOfFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "MinuteOf";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            var dateObject = EvaluationValue.Evaluate(parameters[0], variables);

            if (dateObject.IsNull)
            {
                return default;
            }

            var date = dateObject.AsDateTime(context.CurrentCulture);

            return EvaluationValue.From(date.Minute);
        }

        #endregion
    }
}
