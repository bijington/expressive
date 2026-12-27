using Expressive.Expressions;
using Expressive.Expressions.Binary.Relational;
using System.Collections.Generic;

namespace Expressive.Operators.Relational
{
    /// <summary>Tests whether the left side is strictly larger.</summary>
    /// <syntax>left &gt; right</syntax>
    /// <argument name="left" type="Comparable">The value being tested.</argument>
    /// <argument name="right" type="Comparable">The value to compare against.</argument>
    /// <returns>True when the operands are in strictly descending order.</returns>
    /// <remarks>For a range test, write two separate comparisons and join them with and.</remarks>
    /// <example><code>10 &gt; 9</code><expected type="Boolean">True</expected></example>
    /// <example><code>9 &gt; 9</code><expected type="Boolean">False</expected></example>
    /// <seealso cref="EqualOperator"/>
    /// <seealso cref="GreaterThanOrEqualOperator"/>
    /// <seealso cref="LessThanOperator"/>
    /// <seealso cref="LessThanOrEqualOperator"/>
    /// <seealso cref="NotEqualOperator"/>
    internal class GreaterThanOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { ">" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new GreaterThanExpression(expressions[0], expressions[1], context);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.GreaterThan;
        }

        #endregion
    }
}
