using System.Collections.Generic;

namespace Expressive.Expressions.Binary.Logical
{
    internal class AndExpression : TypedBinaryExpression
    {
        #region Constructors

        public AndExpression(IExpression lhs, IExpression rhs, Context context) : base(lhs, rhs, context)
        {
        }

        #endregion

        internal override EvaluationValue EvaluateCore(EvaluationValue left, IExpression right, IDictionary<string, object> variables) =>
            EvaluationValue.From(left.ToBoolean() && EvaluationValue.Evaluate(right, variables).ToBoolean());
    }
}
