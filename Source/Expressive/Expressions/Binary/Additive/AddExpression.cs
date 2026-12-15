using System.Collections.Generic;
using Expressive.Helpers;

namespace Expressive.Expressions.Binary.Additive
{
    internal class AddExpression : TypedBinaryExpression
    {
        #region Constructors

        public AddExpression(IExpression lhs, IExpression rhs, Context context) : base(lhs, rhs, context)
        {
        }

        #endregion

        internal override EvaluationValue EvaluateCore(EvaluationValue left, IExpression right, IDictionary<string, object> variables)
        {
            var value = EvaluationValue.Evaluate(right, variables);
            if (left.IsNumeric && value.IsNumeric)
                return left.Calculate(EvaluationValue.Operation.Add, value);

            var lhs = left.ToObject();
            if (lhs is string text)
                return EvaluationValue.FromObject(text + value.ToObject());

            return EvaluationValue.FromObject(EvaluateAggregateValues(lhs, value.ToObject(), Numbers.Add));
        }
    }
}
