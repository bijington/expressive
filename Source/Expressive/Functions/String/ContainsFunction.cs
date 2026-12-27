using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.String
{
    /// <summary>Checks whether text contains the search value.</summary>
    /// <syntax>Contains(text, value)</syntax>
    /// <argument name="text" type="String">The source text.</argument>
    /// <argument name="value" type="String">The substring to find.</argument>
    /// <returns>True when the substring occurs in the text. A null input returns false.</returns>
    /// <remarks>The context’s equality comparison controls case matching.</remarks>
    /// <example><code>Contains('reading between the lines', 'the')</code><expected type="Boolean">True</expected></example>
    /// <example><code>Contains('abc', 'Z')</code><expected type="Boolean">False</expected></example>
    /// <seealso cref="StartsWithFunction"/>
    /// <seealso cref="EndsWithFunction"/>
    /// <seealso cref="IndexOfFunction"/>
    /// <seealso cref="RegexFunction"/>
    internal class ContainsFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Contains";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            // TODO: evaluate (no pun intended) whether a cast is correct here.
            var text = EvaluationValue.Evaluate(parameters[0], variables).Get<string>();
            var value = EvaluationValue.Evaluate(parameters[1], variables).Get<string>();

            if (value is null)
            {
                return EvaluationValue.From(false);
            }

            return EvaluationValue.From(text?.IndexOf(value, context.EqualityStringComparison) >= 0);
        }

        #endregion
    }
}
