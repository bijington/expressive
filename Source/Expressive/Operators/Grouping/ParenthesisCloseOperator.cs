using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Operators.Grouping
{
    /// <summary>Ends a group or function argument list. Match each closing parenthesis to an opening one.</summary>
    /// <syntax>)</syntax>
    /// <returns>The value of the completed group or function call.</returns>
    /// <remarks>Nested calls close from the inside out. Each closing parenthesis completes the most recent unclosed group or call.</remarks>
    /// <example><code>(2 + 3) * 4</code><expected type="Int32">20</expected></example>
    /// <example><code>Abs(2 - (3 + 4))</code><expected type="Int32">5</expected></example>
    /// <seealso cref="ParenthesisOpenOperator"/>
    internal class ParenthesisCloseOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { ")" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return expressions[0] ?? expressions[1];
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.ParenthesisClose;
        }

        #endregion
    }
}
