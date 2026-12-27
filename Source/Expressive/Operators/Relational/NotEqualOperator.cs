using Expressive.Expressions;
using Expressive.Expressions.Binary.Relational;
using System.Collections.Generic;

namespace Expressive.Operators.Relational
{
    /// <summary>Tests whether two values differ.</summary>
    /// <syntax>left != right</syntax>
    /// <argument name="left" type="Comparable">The value being tested.</argument>
    /// <argument name="right" type="Comparable">The value to compare against.</argument>
    /// <returns>True when the operands are different.</returns>
    /// <remarks>Two null values compare as equal. A null and a non-null value compare as different.</remarks>
    /// <example><code>3 != 4</code><expected type="Boolean">True</expected></example>
    /// <example><code>3 &lt;&gt; 4</code><expected type="Boolean">True</expected></example>
    /// <example><code>null != 0</code><expected type="Boolean">True</expected></example>
    /// <seealso cref="EqualOperator"/>
    /// <seealso cref="GreaterThanOperator"/>
    /// <seealso cref="GreaterThanOrEqualOperator"/>
    /// <seealso cref="LessThanOperator"/>
    /// <seealso cref="LessThanOrEqualOperator"/>
    internal class NotEqualOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { "!=", "<>" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new NotEqualExpression(expressions[0], expressions[1], context);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.NotEqual;
        }

        #endregion
    }
}
