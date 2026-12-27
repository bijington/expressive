using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Conversion
{
    /// <summary>Formats a value as text with an optional .NET format string.</summary>
    /// <syntax>String(value, [format])</syntax>
    /// <argument name="value" type="Any">The value to format as text.</argument>
    /// <argument name="format" type="String" optional="true">A .NET format string interpreted using the context culture.</argument>
    /// <returns>The converted String, or null for a null input.</returns>
    /// <remarks>Use a date format such as yyyy-MM-dd for dates. A null input stays null.</remarks>
    /// <example><code>String(42, 'D4')</code><expected type="String">"0042"</expected></example>
    /// <example><code>String(42)</code><expected type="String">"42"</expected></example>
    /// <seealso cref="DateFunction"/>
    internal sealed class StringFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "String";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 1);

            var value = EvaluationValue.Evaluate(parameters[0], variables);
            if (value.IsNull)
            {
                return default;
            }

            var format = parameters.Length > 1 ? EvaluationValue.Evaluate(parameters[1], variables).Text : null;
            return EvaluationValue.FromObject(format == null ? value.Format() : value.Format(format, context.CurrentCulture));
        }

        #endregion
    }
}
