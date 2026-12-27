using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Conversion
{
    /// <summary>Parses a date. Supply an exact .NET date format for text with a known layout.</summary>
    /// <syntax>Date(value, [format])</syntax>
    /// <argument name="value" type="Any">A value convertible to a date, or date text matching the supplied format.</argument>
    /// <argument name="format" type="String" optional="true">A .NET format string interpreted using the context culture.</argument>
    /// <returns>The converted DateTime, or null for a null input.</returns>
    /// <remarks>Without a format the context culture determines how ambiguous dates are interpreted.</remarks>
    /// <example><code>Date('31/01/2025', 'dd/MM/yyyy')</code><expected type="DateTime">2025-01-31 00:00:00.000</expected></example>
    /// <example><code>Date('2024-02-29')</code><expected type="DateTime">2024-02-29 00:00:00.000</expected></example>
    /// <seealso cref="StringFunction"/>
    internal sealed class DateFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Date";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 1);

            var objectToConvert = EvaluationValue.Evaluate(parameters[0], variables);

            // No point converting if there is nothing to convert.
            if (objectToConvert.IsNull)
            {
                return default;
            }

            // Safely check for a format parameter.
            if (parameters.Length > 1 &&
                objectToConvert.Text is string dateString)
            {
                var format = EvaluationValue.Evaluate(parameters[1], variables);

                if (format.Text is string formatString)
                {
                    return EvaluationValue.From(DateTime.ParseExact(dateString, formatString, context.CurrentCulture));
                }
            }

            return EvaluationValue.From(objectToConvert.AsDateTime(context.CurrentCulture));
        }

        #endregion
    }
}
