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
            if (TryRead(variables, this.variableName, out var value))
            {
                return value.Value;
            }

            throw new ArgumentException("The variable '" + this.variableName + "' has not been supplied.");
        }

        internal static bool TryRead(IDictionary<string, object> variables, string name, out ExpressiveValue value)
        {
            if (variables is TypedVariables typed)
            {
                return typed.TryRead(name, out value);
            }

            if (variables is null || !variables.TryGetValue(name, out var item))
            {
                value = default;
                return false;
            }

            value = new ExpressiveValue(item is IExpression expression
                ? EvaluationValue.Evaluate(expression, variables)
                : EvaluationValue.FromObject(item));
            return true;
        }

        #endregion
    }
}
