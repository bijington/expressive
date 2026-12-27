using Expressive.Expressions;
using System.Collections.Generic;
using System.Text;

namespace Expressive.Functions.String
{
    /// <summary>Joins values as text in argument order.</summary>
    /// <syntax>Concat(value, ...)</syntax>
    /// <argument name="value" type="Any" repeatable="true">A value or collection to append in order.</argument>
    /// <returns>A single String containing all the supplied values in order.</returns>
    /// <remarks>Insert literal separators as separate arguments.</remarks>
    /// <example><code>Concat('Order ', 42)</code><expected type="String">"Order 42"</expected></example>
    internal class ConcatFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Concat";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            //We can accept 1 parameter that is an array
            this.ValidateParameterCount(parameters, -1, 1);

            var builder = new StringBuilder();
            foreach (var parameter in parameters)
            {
                Append(builder, EvaluationValue.Evaluate(parameter, variables), variables);
            }
            return EvaluationValue.FromObject(builder.ToString());
        }

        private static void Append(StringBuilder builder, EvaluationValue value, IDictionary<string, object> variables)
        {
            if (value.Text != null || value.Enumerable == null)
            {
                builder.Append(value.Format());
                return;
            }

            foreach (var item in value.Enumerable)
            {
                Append(builder, item is IExpression expression
                    ? EvaluationValue.Evaluate(expression, variables)
                    : EvaluationValue.FromObject(item), variables);
            }
        }

        #endregion
    }
}
