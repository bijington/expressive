using System;
using System.Collections.Generic;

namespace Expressive.Expressions
{
    internal class VariableExpression : ITypedExpression
    {
        private readonly string variableName;

        internal VariableExpression(string variableName)
        {
            this.variableName = variableName;
        }

        #region IExpression Members

        /// <inheritdoc />
        public object Evaluate(IDictionary<string, object> variables) => this.EvaluateValue(variables).ToObject();

        public EvaluationValue EvaluateValue(IDictionary<string, object> variables)
        {
            if (variables is null ||
                !variables.TryGetValue(this.variableName, out var variableValue))
            {
                throw new ArgumentException("The variable '" + this.variableName + "' has not been supplied.");
            }

            // Check to see if we have to referred to another expression.
            if (variableValue is IExpression expression)
            {
                return EvaluationValue.Evaluate(expression, variables);
            }

            return EvaluationValue.FromObject(variableValue);
        }

        #endregion
    }
}
