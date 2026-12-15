using System.Collections.Generic;

namespace Expressive.Expressions.Binary
{
    internal abstract class TypedBinaryExpression : BinaryExpressionBase
    {
        protected TypedBinaryExpression(IExpression lhs, IExpression rhs, Context context)
            : base(lhs, rhs, context)
        {
        }

        internal abstract override EvaluationValue EvaluateCore(EvaluationValue left, IExpression right, IDictionary<string, object> variables);

        protected sealed override object EvaluateImpl(object lhsResult, IExpression rightHandSide, IDictionary<string, object> variables) =>
            this.EvaluateCore(EvaluationValue.FromObject(lhsResult), rightHandSide, variables).ToObject();
    }
}
