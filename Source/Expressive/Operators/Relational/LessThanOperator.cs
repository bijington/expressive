using Expressive.Expressions;
using Expressive.Expressions.Binary.Relational;
using System.Collections.Generic;

namespace Expressive.Operators.Relational
{
    /// <summary>Tests whether the left side is strictly smaller.</summary>
    /// <syntax>left &lt; right</syntax>
    /// <argument name="left" type="Comparable">The value being tested.</argument>
    /// <argument name="right" type="Comparable">The value to compare against.</argument>
    /// <returns>True when the operands are in strictly ascending order.</returns>
    /// <remarks>For a range test, write two separate comparisons and join them with and.</remarks>
    /// <example><code>2 &lt; 2</code><expected type="Boolean">False</expected></example>
    /// <example><code>2 &lt; 3</code><expected type="Boolean">True</expected></example>
    /// <seealso cref="EqualOperator"/>
    /// <seealso cref="GreaterThanOperator"/>
    /// <seealso cref="GreaterThanOrEqualOperator"/>
    /// <seealso cref="LessThanOrEqualOperator"/>
    /// <seealso cref="NotEqualOperator"/>
    internal class LessThanOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { "<" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new LessThanExpression(expressions[0], expressions[1], context);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.LessThan;
        }

        #endregion
    }
}
