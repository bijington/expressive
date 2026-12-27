using Expressive.Exceptions;
using System.Collections.Generic;

namespace Expressive.Expressions.Unary
{
    internal abstract class UnaryExpressionBase : ITypedExpression
    {
        #region Fields

        protected readonly IExpression expression;

        #endregion

        internal UnaryExpressionBase(IExpression expression)
        {
            this.expression = expression ?? throw new MissingParticipantException("The right hand side of the operation is missing.");
        }

        #region IExpression Members

        public object Evaluate(IDictionary<string, object> variables) => this.EvaluateValue(variables).ToObject();

        public abstract EvaluationValue EvaluateValue(IDictionary<string, object> variables);

        #endregion
    }
}
