using Expressive.Helpers;
using System.Collections.Generic;

namespace Expressive.Expressions.Unary.Additive
{
    internal class MinusExpression : UnaryExpressionBase
    {
        #region Constructors

        private readonly bool checkOverflow;

        public MinusExpression(IExpression expression, bool checkOverflow = false) : base(expression)
        {
            this.checkOverflow = checkOverflow;
        }

        #endregion

        public override EvaluationValue EvaluateValue(IDictionary<string, object> variables)
        {
            var value = EvaluationValue.Evaluate(this.expression, variables);
            return value.IsNumeric
                ? EvaluationValue.From(0).Calculate(EvaluationValue.Operation.Subtract, value, this.checkOverflow)
                : EvaluationValue.FromObject(Numbers.Subtract(0, value.ToObject()));
        }
    }
}
