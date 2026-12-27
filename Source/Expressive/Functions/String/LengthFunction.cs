using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.String
{
    /// <summary>Counts the UTF-16 code units in a string.</summary>
    /// <syntax>Length(text)</syntax>
    /// <argument name="text" type="String">The source text.</argument>
    /// <returns>The length as an Int32, or null for a null input.</returns>
    /// <example><code>Length('hello')</code><expected type="Int32">5</expected></example>
    /// <example><code>Length('')</code><expected type="Int32">0</expected></example>
    /// <seealso cref="SubstringFunction"/>
    internal class LengthFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Length";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            var value = EvaluationValue.Evaluate(parameters[0], variables);
            return value.IsNull ? default : EvaluationValue.From(value.Format().Length);
        }

        #endregion
    }
}
