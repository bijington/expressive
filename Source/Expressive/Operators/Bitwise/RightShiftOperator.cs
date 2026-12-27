using Expressive.Expressions;
using Expressive.Expressions.Binary.Bitwise;
using System.Collections.Generic;

namespace Expressive.Operators.Bitwise
{
    /// <summary>Shifts the bits of an integer right by the specified count.</summary>
    /// <syntax>left &gt;&gt; right</syntax>
    /// <argument name="left" type="Integer">The bits to shift.</argument>
    /// <argument name="right" type="Integer">The number of positions to shift.</argument>
    /// <returns>An Int32 containing the shifted value.</returns>
    /// <remarks>Both operands are converted to UInt16 before the operation. Use whole numbers from 0 to 65535. Only the low five bits of the shift count are used.</remarks>
    /// <example><code>12 &gt;&gt; 2</code><expected type="Int32">3</expected></example>
    /// <example><code>7 &gt;&gt; 1</code><expected type="Int32">3</expected></example>
    /// <seealso cref="BitwiseAndOperator"/>
    /// <seealso cref="BitwiseExclusiveOrOperator"/>
    /// <seealso cref="BitwiseOrOperator"/>
    /// <seealso cref="LeftShiftOperator"/>
    internal class RightShiftOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { ">>" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new RightShiftExpression(expressions[0], expressions[1], context);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.RightShift;
        }

        #endregion
    }
}
