using Expressive.Expressions;
using Expressive.Expressions.Unary.Logical;
using System.Collections.Generic;

namespace Expressive.Operators.Logical
{
    /// <summary>Inverts the truth value of its operand.</summary>
    /// <syntax>! value</syntax>
    /// <argument name="value" type="Boolean">The condition to invert.</argument>
    /// <returns>True for a false condition and false for a true condition.</returns>
    /// <remarks>Group a compound condition in parentheses to invert it as a whole.</remarks>
    /// <example><code>! false</code><expected type="Boolean">True</expected></example>
    /// <example><code>not false</code><expected type="Boolean">True</expected></example>
    /// <example><code>!(2 &lt; 3)</code><expected type="Boolean">False</expected></example>
    /// <seealso cref="AndOperator"/>
    /// <seealso cref="OrOperator"/>
    internal class NotOperator : OperatorBase
    {
        #region IOperator Members

        public override IEnumerable<string> Tags => new[] { "!", "not" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new NotExpression(expressions[0] ?? expressions[1]);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.Not;
        }

        #endregion
    }
}
