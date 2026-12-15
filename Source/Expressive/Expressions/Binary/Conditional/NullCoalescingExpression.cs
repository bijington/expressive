using System.Collections.Generic;

namespace Expressive.Expressions.Binary.Conditional
{
    internal class NullCoalescingExpression : TypedBinaryExpression
    {
        #region Constructors

        public NullCoalescingExpression(IExpression lhs, IExpression rhs, Context context) : base(lhs, rhs, context)
        {
        }

        #endregion

        internal override EvaluationValue EvaluateCore(EvaluationValue left, IExpression right, IDictionary<string, object> variables)
        {
            var value = EvaluationValue.Evaluate(right, variables);
            if (!left.IsCollection && !value.IsCollection)
            {
                return left.IsNull ? value : left;
            }

            return EvaluationValue.FromObject(EvaluateAggregateValues(left.ToObject(), value.ToObject(), (l, r) => l ?? r));
        }
    }
}
