using Expressive.Exceptions;
using System.Collections.Generic;

namespace Expressive.Expressions
{
    internal class ParenthesisedExpression : ITypedExpression
    {
        private readonly IExpression innerExpression;

        internal ParenthesisedExpression(IExpression innerExpression)
        {
            this.innerExpression = innerExpression;
        }

        #region IExpression Members

        public object Evaluate(IDictionary<string, object> variables) => this.EvaluateValue(variables).ToObject();

        public EvaluationValue EvaluateValue(IDictionary<string, object> variables)
        {
            if (this.innerExpression is null)
            {
                throw new MissingParticipantException("Missing contents inside ().");
            }

            return EvaluationValue.Evaluate(this.innerExpression, variables);
        }

        #endregion
    }
}
