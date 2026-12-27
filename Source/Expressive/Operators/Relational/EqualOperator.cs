using Expressive.Expressions;
using Expressive.Expressions.Binary.Relational;
using System.Collections.Generic;

namespace Expressive.Operators.Relational
{
    /// <summary>Tests for equality. IgnoreCaseForEquality enables case-insensitive text comparisons.</summary>
    /// <syntax>left = right</syntax>
    /// <argument name="left" type="Comparable">The value being tested.</argument>
    /// <argument name="right" type="Comparable">The value to compare against.</argument>
    /// <returns>True when the operands are equal.</returns>
    /// <remarks>Two null values compare as equal. A null and a non-null value compare as different.</remarks>
    /// <example><code>'a' = 'A'</code><expected type="Boolean">False</expected></example>
    /// <example><code>'a' == 'A'</code><expected type="Boolean">False</expected></example>
    /// <example><code>null == null</code><expected type="Boolean">True</expected></example>
    /// <seealso cref="GreaterThanOperator"/>
    /// <seealso cref="GreaterThanOrEqualOperator"/>
    /// <seealso cref="LessThanOperator"/>
    /// <seealso cref="LessThanOrEqualOperator"/>
    /// <seealso cref="NotEqualOperator"/>
    internal class EqualOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { "=", "==" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new EqualExpression(expressions[0], expressions[1], context);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.Equal;
        }

        #endregion
    }
}
