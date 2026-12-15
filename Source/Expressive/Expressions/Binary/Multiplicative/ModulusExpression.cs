using Expressive.Helpers;
using System.Collections.Generic;

namespace Expressive.Expressions.Binary.Multiplicative
{
    internal class ModulusExpression : TypedBinaryExpression
    {
        #region Constructors

        public ModulusExpression(IExpression lhs, IExpression rhs, Context context) : base(lhs, rhs, context)
        {
        }

        #endregion

        internal override EvaluationValue EvaluateCore(EvaluationValue left, IExpression right, IDictionary<string, object> variables)
        {
            var value = EvaluationValue.Evaluate(right, variables);
            if (left.IsNumeric && value.IsNumeric)
            {
                return left.Calculate(EvaluationValue.Operation.Modulus, value);
            }

            if ((left.IsNull || value.IsNull) && !left.IsCollection && !value.IsCollection)
            {
                return default;
            }

            return EvaluationValue.FromObject(EvaluateAggregateValues(left.ToObject(), value.ToObject(), Numbers.Modulus));
        }
    }
}
