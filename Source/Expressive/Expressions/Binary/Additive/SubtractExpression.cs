using Expressive.Helpers;
using System;
using System.Collections.Generic;

namespace Expressive.Expressions.Binary.Additive
{
    internal class SubtractExpression : TypedBinaryExpression
    {
        #region Constructors

        public SubtractExpression(IExpression lhs, IExpression rhs, Context context) : base(lhs, rhs, context)
        {
        }

        #endregion

        internal override EvaluationValue EvaluateCore(EvaluationValue left, IExpression right, IDictionary<string, object> variables)
        {
            var value = EvaluationValue.Evaluate(right, variables);
            if (left.IsNumeric && value.IsNumeric)
            {
                return left.Calculate(EvaluationValue.Operation.Subtract, value, this.Context.CheckedArithmetic);
            }

            if ((left.IsNull || value.IsNull) && !left.IsCollection && !value.IsCollection)
            {
                return default;
            }

            return EvaluationValue.FromObject(EvaluateAggregateValues(left.ToObject(), value.ToObject(),
                this.Context.CheckedArithmetic ? (Func<object, object, object>)Numbers.CheckedSubtract : Numbers.Subtract));
        }
    }
}
