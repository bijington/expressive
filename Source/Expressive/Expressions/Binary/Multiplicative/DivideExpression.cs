using Expressive.Helpers;
using System;
using System.Collections.Generic;

namespace Expressive.Expressions.Binary.Multiplicative
{
    internal class DivideExpression : TypedBinaryExpression
    {
        #region Constructors

        public DivideExpression(IExpression lhs, IExpression rhs, Context context) : base(lhs, rhs, context)
        {
        }

        #endregion

        internal override EvaluationValue EvaluateCore(EvaluationValue left, IExpression right, IDictionary<string, object> variables)
        {
            var value = EvaluationValue.Evaluate(right, variables);
            if (left.IsNumeric && value.IsNumeric)
            {
                return left.Calculate(EvaluationValue.Operation.Divide, value);
            }

            if ((left.IsNull || value.IsNull) && !left.IsCollection && !value.IsCollection)
            {
                return default;
            }

            return EvaluationValue.FromObject(EvaluateAggregateValues(left.ToObject(), value.ToObject(), (l, r) =>
                l is null || r is null || IsReal(l) || IsReal(r)
                    ? Numbers.Divide(l, r)
                    : Numbers.Divide(Convert.ToDouble(l), r)));
        }

        private static bool IsReal(object value)
        {
            var typeCode = TypeHelper.GetTypeCode(value);

            return typeCode == TypeCode.Decimal || typeCode == TypeCode.Double || typeCode == TypeCode.Single;
        }
    }
}
