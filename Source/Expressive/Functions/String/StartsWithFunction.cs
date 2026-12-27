using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.String
{
    /// <summary>Tests the start of a string.</summary>
    /// <syntax>StartsWith(text, prefix)</syntax>
    /// <argument name="text" type="String">The source text.</argument>
    /// <argument name="prefix" type="String">The text to look for at the beginning.</argument>
    /// <returns>True when the prefix matches. A null input returns false.</returns>
    /// <remarks>The context’s equality comparison controls case matching.</remarks>
    /// <example><code>StartsWith('invoice-42', 'invoice-')</code><expected type="Boolean">True</expected></example>
    /// <seealso cref="EndsWithFunction"/>
    /// <seealso cref="ContainsFunction"/>
    /// <seealso cref="IndexOfFunction"/>
    /// <seealso cref="RegexFunction"/>
    internal class StartsWithFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "StartsWith";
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

            return EvaluationValue.From(text?.StartsWith(value, context.EqualityStringComparison) == true);
        }

        #endregion
    }
}
