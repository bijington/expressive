using Expressive.Expressions;
using Expressive.Expressions.Binary.Logical;
using System.Collections.Generic;

namespace Expressive.Operators.Logical
{
    /// <summary>Combines two conditions and stops at the first false value.</summary>
    /// <syntax>left &amp;&amp; right</syntax>
    /// <argument name="left" type="Boolean">The first condition to check.</argument>
    /// <argument name="right" type="Boolean">The condition to check only when the first is true.</argument>
    /// <returns>True when both conditions are true.</returns>
    /// <remarks>Short-circuiting can guard an expression that would otherwise fail.</remarks>
    /// <example><code>true &amp;&amp; false</code><expected type="Boolean">False</expected></example>
    /// <example><code>true and false</code><expected type="Boolean">False</expected></example>
    /// <example><code>false &amp;&amp; [Missing]</code><expected type="Boolean">False</expected></example>
    /// <seealso cref="NotOperator"/>
    /// <seealso cref="OrOperator"/>
    internal class AndOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { "&&", "and" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new AndExpression(expressions[0], expressions[1], context);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.And;
        }

        #endregion
    }
}
