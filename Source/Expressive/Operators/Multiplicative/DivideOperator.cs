using Expressive.Expressions;
using Expressive.Expressions.Binary.Multiplicative;
using System.Collections.Generic;

namespace Expressive.Operators.Multiplicative
{
    /// <summary>Divides the left operand by the right. Integer inputs can give a fractional result.</summary>
    /// <syntax>left / right</syntax>
    /// <argument name="left" type="Number">The dividend.</argument>
    /// <argument name="right" type="Number">The divisor.</argument>
    /// <returns>The quotient. Dividing two Int32 values produces a Double.</returns>
    /// <remarks>Use Integer or Truncate explicitly if the fractional part is unwanted. Integer conversion and truncation can differ.</remarks>
    /// <example><code>5 / 2</code><expected type="Double">2.5</expected></example>
    /// <example><code>5 ÷ 2</code><expected type="Double">2.5</expected></example>
    /// <example><code>Truncate(5 / 2)</code><expected type="Double">2</expected></example>
    /// <seealso cref="ModulusOperator"/>
    /// <seealso cref="MultiplyOperator"/>
    internal class DivideOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { "/", "\u00f7" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new DivideExpression(expressions[0], expressions[1], context);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.Divide;
        }

        #endregion
    }
}
