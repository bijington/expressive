using System.Collections.Generic;
using Expressive.Helpers;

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
                return left.Calculate(EvaluationValue.Operation.Modulus, value);

            return EvaluationValue.FromObject(EvaluateAggregateValues(left.ToObject(), value.ToObject(), Numbers.Modulus));
        }
    }
}
