using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Conversion
{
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
