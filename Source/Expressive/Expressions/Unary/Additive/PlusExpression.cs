using System.Collections.Generic;
using Expressive.Helpers;

namespace Expressive.Expressions.Unary.Additive
{
    internal class PlusExpression : UnaryExpressionBase
    {
        #region Constructors

        public PlusExpression(IExpression expression) : base(expression)
        {
        }

        #endregion

        public override EvaluationValue EvaluateValue(IDictionary<string, object> variables)
        {
            var value = EvaluationValue.Evaluate(this.expression, variables);
            return value.IsNumeric
                ? EvaluationValue.From(0).Calculate(EvaluationValue.Operation.Add, value)
                : EvaluationValue.FromObject(Numbers.Add(0, value.ToObject()));
        }
    }
}
