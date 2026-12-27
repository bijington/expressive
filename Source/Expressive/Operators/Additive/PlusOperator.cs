using Expressive.Expressions;
using Expressive.Expressions.Binary.Additive;
using Expressive.Expressions.Unary.Additive;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Expressive.Operators.Additive
{
    /// <summary>Adds numbers or appends a value to a string.</summary>
    /// <syntax>left + right</syntax>
    /// <argument name="left" type="Number or String">The first addend or the text to start with.</argument>
    /// <argument name="right" type="Any">The second addend or the value to append.</argument>
    /// <returns>The sum, or a String if the left operand is text.</returns>
    /// <remarks>A leading plus keeps the sign of a numeric operand. Use Concat for an explicit text join.</remarks>
    /// <example><code>7 + 3</code><expected type="Int32">10</expected></example>
    /// <example><code>+5</code><expected type="Int32">5</expected></example>
    /// <example><code>'Order ' + 42</code><expected type="String">"Order 42"</expected></example>
    /// <seealso cref="SubtractOperator"/>
    internal class PlusOperator : OperatorBase
    {
        #region IOperator Members

        public override IEnumerable<string> Tags => new[] { "+" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            if (IsUnary(previousToken))
            {
                return new PlusExpression(expressions[0] ?? expressions[1]);
            }

            return new AddExpression(expressions[0], expressions[1], context);
        }

        public override Token[] GetInnerCaptiveTokens(Token[] allCaptiveTokens)
        {
            return allCaptiveTokens.Skip(1).ToArray();
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return IsUnary(previousToken) ? OperatorPrecedence.UnaryPlus : OperatorPrecedence.Add;
        }

        #endregion

        private static bool IsUnary(Token previousToken)
        {
            return string.IsNullOrEmpty(previousToken?.CurrentToken) ||
                string.Equals(previousToken.CurrentToken, "(", StringComparison.Ordinal) ||
                previousToken.CurrentToken.IsArithmeticOperator();
        }
    }
}
