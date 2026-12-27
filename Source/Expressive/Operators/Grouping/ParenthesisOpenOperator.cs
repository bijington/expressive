using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Operators.Grouping
{
    /// <summary>Starts a group. The enclosed expression is evaluated as a unit.</summary>
    /// <syntax>(</syntax>
    /// <returns>The value of the grouped expression.</returns>
    /// <remarks>An opening parenthesis after a function name starts its argument list. Match it with a closing parenthesis.</remarks>
    /// <example><code>(2 + 3) * 4</code><expected type="Int32">20</expected></example>
    /// <example><code>2 + 3 * 4</code><expected type="Int32">14</expected></example>
    /// <seealso cref="ParenthesisCloseOperator"/>
    internal class ParenthesisOpenOperator : IOperator
    {
        #region IOperator Members

        public IEnumerable<string> Tags => new[] { "(" };

        public IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new ParenthesisedExpression(expressions[0] ?? expressions[1]);
        }

        public bool CanGetCaptiveTokens(Token previousToken, Token token, Queue<Token> remainingTokens)
        {
            // The opening token is always captured, even if the queue is empty.
            return true;
        }

        public Token[] GetCaptiveTokens(Token previousToken, Token token, Queue<Token> remainingTokens)
        {
            var result = new List<Token>();

            result.Add(token);

            var parenCount = 1;

            while (remainingTokens.Count > 0)
            {
                var nextToken = remainingTokens.Dequeue();

                result.Add(nextToken);

                if (string.Equals(nextToken.CurrentToken, "(", StringComparison.Ordinal))
                {
                    parenCount++;
                }
                else if (string.Equals(nextToken.CurrentToken, ")", StringComparison.Ordinal))
                {
                    parenCount--;
                }

                if (parenCount <= 0)
                {
                    break;
                }
            }

            return result.ToArray();
        }

        public Token[] GetInnerCaptiveTokens(Token[] allCaptiveTokens)
        {
            var inner = new Token[Math.Max(0, allCaptiveTokens.Length - 2)];
            if (inner.Length > 0)
            {
                Array.Copy(allCaptiveTokens, 1, inner, 0, inner.Length);
            }

            return inner;
        }

        public OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.ParenthesisOpen;
        }

        #endregion
    }
}
