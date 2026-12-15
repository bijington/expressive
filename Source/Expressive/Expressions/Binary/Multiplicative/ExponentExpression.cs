using Expressive.Helpers;
using System;
using System.Collections.Generic;

namespace Expressive.Expressions.Binary.Multiplicative
{
    internal class ExponentExpression : TypedBinaryExpression
    {
        #region Constructors

        public ExponentExpression(IExpression lhs, IExpression rhs, Context context) : base(lhs, rhs, context)
        {
        }

        #endregion

        internal override EvaluationValue EvaluateCore(EvaluationValue left, IExpression right, IDictionary<string, object> variables)
        {
            var value = EvaluationValue.Evaluate(right, variables);
            if (!left.IsCollection && !value.IsCollection)
            {
                return EvaluationValue.From(Math.Pow(left.AsDouble(), value.AsDouble()));
            }

            return EvaluationValue.FromObject(EvaluateAggregateValues(left.ToObject(), value.ToObject(), (l, r) => Math.Pow(Convert.ToDouble(l), Convert.ToDouble(r))));
        }
    }
}
