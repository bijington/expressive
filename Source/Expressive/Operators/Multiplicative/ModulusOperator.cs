using Expressive.Expressions;
using Expressive.Expressions.Binary.Multiplicative;
using System.Collections.Generic;

namespace Expressive.Operators.Multiplicative
{
    /// <summary>Returns the remainder of division. Compare with IEEERemainder for a different rounding rule.</summary>
    /// <syntax>left % right</syntax>
    /// <argument name="left" type="Number">The dividend.</argument>
    /// <argument name="right" type="Number">The divisor.</argument>
    /// <returns>The remainder after division.</returns>
    /// <remarks>Use a divisor of 2 to check whether a whole number is even.</remarks>
    /// <example><code>7 % 2</code><expected type="Int32">1</expected></example>
    /// <example><code>7 mod 2</code><expected type="Int32">1</expected></example>
    /// <example><code>(8 % 2) = 0</code><expected type="Boolean">True</expected></example>
    /// <seealso cref="DivideOperator"/>
    /// <seealso cref="MultiplyOperator"/>
    internal class ModulusOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { "%", "mod" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new ModulusExpression(expressions[0], expressions[1], context);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.Modulus;
        }

        #endregion
    }
}
