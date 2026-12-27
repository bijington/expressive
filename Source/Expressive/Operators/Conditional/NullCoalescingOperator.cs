using Expressive.Expressions;
using Expressive.Expressions.Binary.Conditional;
using System.Collections.Generic;

namespace Expressive.Operators.Conditional
{
    /// <summary>Uses the right operand as a fallback when the left operand is null.</summary>
    /// <syntax>left ?? right</syntax>
    /// <argument name="left" type="Any">The preferred value, which may be null.</argument>
    /// <argument name="right" type="Any">The fallback value.</argument>
    /// <returns>The first value if present, otherwise the fallback value.</returns>
    /// <remarks>Both expressions are evaluated. A missing variable raises an error even in the fallback. Use If to evaluate only a selected branch.</remarks>
    /// <example><code>null ?? 42</code></example>
    /// <example><code>0 ?? 42</code></example>
    /// <example><code>false ?? true</code></example>
    internal class NullCoalescingOperator : OperatorBase
    {
        #region OperatorBase Members

        public override IEnumerable<string> Tags => new[] { "??" };

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            return new NullCoalescingExpression(expressions[0], expressions[1], context);
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken)
        {
            return OperatorPrecedence.NullCoalescing;
        }

        #endregion
    }
}
