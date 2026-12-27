using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.String
{
    /// <summary>Extracts length characters from a zero-based start index.</summary>
    /// <syntax>Substring(text, start, length)</syntax>
    /// <argument name="text" type="String">The source text.</argument>
    /// <argument name="start" type="Integer">The zero-based position in the original text.</argument>
    /// <argument name="length" type="Integer">The number of UTF-16 code units to extract.</argument>
    /// <returns>The extracted String, or null for a null input.</returns>
    /// <remarks>Keep start and length nonnegative and their sum within the text length.</remarks>
    /// <example><code>Substring('abcdef', 2, 3)</code><expected type="String">"cde"</expected></example>
    /// <seealso cref="LengthFunction"/>
    internal class SubstringFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Substring";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 3, 3);

            var value = EvaluationValue.Evaluate(parameters[0], variables);
            if (value.IsNull)
            {
                return default;
            }

            var text = value.Format();
            var start = EvaluationValue.Evaluate(parameters[1], variables).Get<int>();
            var length = EvaluationValue.Evaluate(parameters[2], variables).Get<int>();
            return EvaluationValue.FromObject(text?.Substring(start, length));
        }

        #endregion
    }
}
