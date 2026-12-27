using Expressive.Expressions;
using Expressive.Expressions.Binary.Logical;
using System.Collections.Generic;

namespace Expressive.Operators.Logical
{
    /// <summary>Combines two conditions and stops at the first true value.</summary>
    /// <syntax>left || right</syntax>
    /// <argument name="left" type="Boolean">The first condition to check.</argument>
    /// <argument name="right" type="Boolean">The condition to check only when the first is false.</argument>
    /// <returns>True when either or both conditions are true.</returns>
    /// <remarks>A true first condition avoids reading variables on the right.</remarks>
    /// <example><code>false || true</code><expected type="Boolean">True</expected></example>
    /// <example><code>false or true</code><expected type="Boolean">True</expected></example>
    /// <example><code>true || [Missing]</code><expected type="Boolean">True</expected></example>
    /// <seealso cref="AndOperator"/>
    /// <seealso cref="NotOperator"/>
    internal class OrOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { "||", "or" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new OrExpression(expressions[0], expressions[1], context);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.Or;
        }

        #endregion
    }
}
