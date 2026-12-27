using Expressive.Helpers;
using System;
using System.Collections.Generic;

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
            {
                return left.Calculate(EvaluationValue.Operation.Add, value, this.Context.CheckedArithmetic);
            }

            if (left.Text is string text)
            {
                return EvaluationValue.FromObject(text + value.Format());
            }

            if ((left.IsNull || value.IsNull) && !left.IsCollection && !value.IsCollection)
            {
                return default;
            }

            return EvaluationValue.FromObject(EvaluateAggregateValues(left.ToObject(), value.ToObject(),
                this.Context.CheckedArithmetic ? (Func<object, object, object>)Numbers.CheckedAdd : Numbers.Add));
        }
    }
}
