using System.Collections.Generic;

namespace Expressive.Expressions.Binary.Relational
{
    internal class NotEqualExpression : TypedBinaryExpression
    {
        #region Constructors

        public NotEqualExpression(IExpression lhs, IExpression rhs, Context context) : base(lhs, rhs, context)
        {
        }

        #endregion

        internal override EvaluationValue EvaluateCore(EvaluationValue left, IExpression right, IDictionary<string, object> variables)
        {
            var value = EvaluationValue.Evaluate(right, variables);
            if (left.IsNull || value.IsNull)
            {
                return EvaluationValue.From(left.IsNull != value.IsNull);
            }

            return EvaluationValue.From(left.Compare(value, this.Context) != 0);
        }
    }
}
