using System;
using System.Collections.Generic;

namespace Expressive.Expressions.Binary.Bitwise
{
    internal class BitwiseExclusiveOrExpression : TypedBinaryExpression
    {
        #region Constructors

        public BitwiseExclusiveOrExpression(IExpression lhs, IExpression rhs, Context context) : base(lhs, rhs, context)
        {
        }

        #endregion

        internal override EvaluationValue EvaluateCore(EvaluationValue left, IExpression right, IDictionary<string, object> variables)
        {
            var value = EvaluationValue.Evaluate(right, variables);
            if (!left.IsCollection && !value.IsCollection)
            {
                return EvaluationValue.From(left.ToUInt16() ^ value.ToUInt16());
            }

            return EvaluationValue.FromObject(EvaluateAggregateValues(left.ToObject(), value.ToObject(), (l, r) => Convert.ToUInt16(l) ^ Convert.ToUInt16(r)));
        }
    }
}
