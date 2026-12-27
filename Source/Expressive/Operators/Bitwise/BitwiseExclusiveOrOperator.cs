using Expressive.Expressions;
using Expressive.Expressions.Binary.Bitwise;
using System.Collections.Generic;

namespace Expressive.Operators.Bitwise
{
    /// <summary>Bitwise XOR sets bits that differ between the two integers. Use Pow for exponentiation.</summary>
    /// <syntax>left ^ right</syntax>
    /// <argument name="left" type="Integer">The first bit pattern.</argument>
    /// <argument name="right" type="Integer">The second bit pattern.</argument>
    /// <returns>An Int32 containing the bits set in exactly one input.</returns>
    /// <remarks>Both operands are converted to UInt16 before the operation. Use whole numbers from 0 to 65535.</remarks>
    /// <example><code>6 ^ 3</code><expected type="Int32">5</expected></example>
    /// <example><code>6 ^ 6</code><expected type="Int32">0</expected></example>
    /// <seealso cref="BitwiseAndOperator"/>
    /// <seealso cref="BitwiseOrOperator"/>
    /// <seealso cref="LeftShiftOperator"/>
    /// <seealso cref="RightShiftOperator"/>
    internal class BitwiseExclusiveOrOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { "^" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new BitwiseExclusiveOrExpression(expressions[0], expressions[1], context);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.BitwiseXOr;
        }

        #endregion
    }
}
