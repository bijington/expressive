using Expressive.Expressions;
using Expressive.Expressions.Binary.Additive;
using Expressive.Expressions.Unary.Additive;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Expressive.Operators.Additive
{
    /// <summary>Subtracts the right operand from the left.</summary>
    /// <syntax>left - right</syntax>
    /// <argument name="left" type="Number">The starting value.</argument>
    /// <argument name="right" type="Number">The amount to remove.</argument>
    /// <returns>The difference between the two numbers.</returns>
    /// <remarks>A leading minus negates a single operand. Parentheses let you negate an entire expression.</remarks>
    /// <example><code>7 - 3</code><expected type="Int32">4</expected></example>
    /// <example><code>7 − 3</code><expected type="Int32">4</expected></example>
    /// <example><code>-5</code><expected type="Int32">-5</expected></example>
    /// <example><code>-(2 + 3)</code><expected type="Int32">-5</expected></example>
    /// <seealso cref="PlusOperator"/>
    internal class SubtractOperator : OperatorBase
    {
        #region IOperator Members

        public override IEnumerable<string> Tags => new[] { "-", "\u2212" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            if (IsUnary(previousToken))
            {
                return new MinusExpression(expressions[0] ?? expressions[1], context?.CheckedArithmetic ?? false);
            }

            return new SubtractExpression(expressions[0], expressions[1], context);
        }

        public override Token[] GetInnerCaptiveTokens(Token[] allCaptiveTokens)
        {
            return allCaptiveTokens.Skip(1).ToArray();
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return IsUnary(previousToken) ? OperatorPrecedence.UnaryMinus : OperatorPrecedence.Subtract;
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
