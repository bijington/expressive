using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.String
{
    /// <summary>Adds padding before the text to reach a total width.</summary>
    /// <syntax>PadLeft(text, width, character)</syntax>
    /// <argument name="text" type="String">The source text.</argument>
    /// <argument name="width" type="Integer">The target width including the original text.</argument>
    /// <argument name="character" type="String">Nonempty text whose first character supplies the padding.</argument>
    /// <returns>The padded String, or null if the text or width is null.</returns>
    /// <remarks>Width includes the original text. Shorter widths leave it unchanged.</remarks>
    /// <example><code>PadLeft('42', 5, '0')</code><expected type="String">"00042"</expected></example>
    /// <seealso cref="PadRightFunction"/>
    internal class PadLeftFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "PadLeft";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 3, 3);

            var value = EvaluationValue.Evaluate(parameters[0], variables);
            var length = EvaluationValue.Evaluate(parameters[1], variables);
            if (value.IsNull || length.IsNull)
            {
                return default;
            }

            var text = value.Format();
            var width = length.ToInt32();
            var padding = EvaluationValue.Evaluate(parameters[2], variables).Reference;
            var character = padding is char c ? c : padding is string s ? s[0] : ' ';
            return EvaluationValue.FromObject(text.PadLeft(width, character));
        }

        #endregion
    }
}
