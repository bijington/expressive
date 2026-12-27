using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.String
{
    /// <summary>Tests the end of a string.</summary>
    /// <syntax>EndsWith(text, suffix)</syntax>
    /// <argument name="text" type="String">The source text.</argument>
    /// <argument name="suffix" type="String">The text to look for at the end.</argument>
    /// <returns>True when the suffix matches. A null input returns false.</returns>
    /// <remarks>The context’s equality comparison controls case matching.</remarks>
    /// <example><code>EndsWith('report.csv', '.csv')</code><expected type="Boolean">True</expected></example>
    /// <seealso cref="StartsWithFunction"/>
    /// <seealso cref="ContainsFunction"/>
    /// <seealso cref="IndexOfFunction"/>
    /// <seealso cref="RegexFunction"/>
    internal class EndsWithFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "EndsWith";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var text = EvaluationValue.Evaluate(parameters[0], variables).Get<string>();
            var value = EvaluationValue.Evaluate(parameters[1], variables).Get<string>();

            if (value is null)
            {
                return EvaluationValue.From(false);
            }

            return EvaluationValue.From(text?.EndsWith(value, context.EqualityStringComparison) == true);
        }

        #endregion
    }
}
