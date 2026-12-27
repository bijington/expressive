using Expressive.Expressions;
using Expressive.Expressions.Binary.Relational;
using System.Collections.Generic;

namespace Expressive.Operators.Relational
{
    /// <summary>Tests whether the left side stays within an inclusive upper limit.</summary>
    /// <syntax>left &lt;= right</syntax>
    /// <argument name="left" type="Comparable">The value being tested.</argument>
    /// <argument name="right" type="Comparable">The value to compare against.</argument>
    /// <returns>True when the operands are in ascending order or equal.</returns>
    /// <remarks>For a range test, write two separate comparisons and join them with and.</remarks>
    /// <example><code>3 &lt;= 3</code><expected type="Boolean">True</expected></example>
    /// <example><code>10 &lt;= 9</code><expected type="Boolean">False</expected></example>
    /// <seealso cref="EqualOperator"/>
    /// <seealso cref="GreaterThanOperator"/>
    /// <seealso cref="GreaterThanOrEqualOperator"/>
    /// <seealso cref="LessThanOperator"/>
    /// <seealso cref="NotEqualOperator"/>
    internal class LessThanOrEqualOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { "<=" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new LessThanOrEqualExpression(expressions[0], expressions[1], context);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.LessThanOrEqual;
        }

        #endregion
    }
}
