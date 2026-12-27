using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    /// <summary>Moves a date by the given number of years.</summary>
    /// <syntax>AddYears(date, years)</syntax>
    /// <argument name="date" type="DateTime">The date and time to use.</argument>
    /// <argument name="years" type="Integer">The signed number of whole years to add.</argument>
    /// <returns>The adjusted DateTime, or null if either input is null.</returns>
    /// <remarks>Pass a negative amount to move backwards.</remarks>
    /// <example><code>AddYears(#2024-02-28 12:30:15#, 2)</code><expected type="DateTime">2026-02-28 12:30:15.000</expected></example>
    /// <example><code>AddYears(#2024-02-29#, 1)</code><expected type="DateTime">2025-02-28 00:00:00.000</expected></example>
    /// <seealso cref="YearOfFunction"/>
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
