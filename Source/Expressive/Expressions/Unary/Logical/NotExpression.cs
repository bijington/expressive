using System.Collections.Generic;

namespace Expressive.Expressions.Unary.Logical
{
    internal class NotExpression : UnaryExpressionBase
    {
        #region Constructors

        public NotExpression(IExpression expression) : base(expression)
        {
        }

        #endregion

        public override EvaluationValue EvaluateValue(IDictionary<string, object> variables)
        {
            var value = EvaluationValue.Evaluate(this.expression, variables);
            return value.IsNull ? value : EvaluationValue.From(!value.ToBoolean());
        }
    }
}
