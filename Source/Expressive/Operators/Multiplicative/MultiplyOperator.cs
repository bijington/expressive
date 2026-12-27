using Expressive.Expressions;
using Expressive.Expressions.Binary.Multiplicative;
using System.Collections.Generic;

namespace Expressive.Operators.Multiplicative
{
    /// <summary>Multiplies two numbers.</summary>
    /// <syntax>left * right</syntax>
    /// <argument name="left" type="Number">The first factor.</argument>
    /// <argument name="right" type="Number">The second factor.</argument>
    /// <returns>The product of the operands.</returns>
    /// <remarks>Multiplication binds more tightly than addition.</remarks>
    /// <example><code>6 * 7</code><expected type="Int32">42</expected></example>
    /// <example><code>6 × 7</code><expected type="Int32">42</expected></example>
    /// <example><code>2 + 3 × 4</code><expected type="Int32">14</expected></example>
    /// <seealso cref="DivideOperator"/>
    /// <seealso cref="ModulusOperator"/>
    internal class MultiplyOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { "*", "\u00d7" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new MultiplyExpression(expressions[0], expressions[1], context);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.Multiply;
        }

        #endregion
    }
}
