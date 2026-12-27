using Expressive.Expressions;
using Expressive.Expressions.Binary.Bitwise;
using System.Collections.Generic;

namespace Expressive.Operators.Bitwise
{
    /// <summary>Keeps only bits set in both integers. Useful for testing a mask.</summary>
    /// <syntax>left &amp; right</syntax>
    /// <argument name="left" type="Integer">The first bit pattern.</argument>
    /// <argument name="right" type="Integer">The second bit pattern.</argument>
    /// <returns>An Int32 containing the bits common to both inputs.</returns>
    /// <remarks>Both operands are converted to UInt16 before the operation. Use whole numbers from 0 to 65535.</remarks>
    /// <example><code>6 &amp; 3</code><expected type="Int32">2</expected></example>
    /// <example><code>(6 &amp; 2) = 2</code><expected type="Boolean">True</expected></example>
    /// <seealso cref="BitwiseExclusiveOrOperator"/>
    /// <seealso cref="BitwiseOrOperator"/>
    /// <seealso cref="LeftShiftOperator"/>
    /// <seealso cref="RightShiftOperator"/>
    internal class BitwiseAndOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { "&" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new BitwiseAndExpression(expressions[0], expressions[1], context);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.BitwiseAnd;
        }

        #endregion
    }
}
