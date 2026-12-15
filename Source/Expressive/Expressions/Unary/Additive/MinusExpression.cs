using Expressive.Helpers;
using System.Collections.Generic;

namespace Expressive.Expressions.Unary.Additive
{
    internal class MinusExpression : UnaryExpressionBase
    {
        #region Constructors

        public MinusExpression(IExpression expression) : base(expression)
        {
        }

        #endregion

        public override EvaluationValue EvaluateValue(IDictionary<string, object> variables)
        {
            var value = EvaluationValue.Evaluate(this.expression, variables);
            return value.IsNumeric
                ? EvaluationValue.From(0).Calculate(EvaluationValue.Operation.Subtract, value)
                : EvaluationValue.FromObject(Numbers.Subtract(0, value.ToObject()));
        }
    }
}
