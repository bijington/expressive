using System.Collections.Generic;

namespace Expressive.Expressions
{
    internal class ConstantValueExpression : ITypedExpression
    {
        private EvaluationValue Value
        {
            get;
        }

        internal ConstantValueExpression(EvaluationValue value)
        {
            this.Value = value;
        }

        internal ConstantValueExpression(object value)
        {
            this.Value = EvaluationValue.FromObject(value);
        }

        public EvaluationValue EvaluateValue(IDictionary<string, object> variables) => this.Value;

        #region IExpression Members

        public object Evaluate(IDictionary<string, object> variables)
        {
            return this.Value.ToObject();
        }

        #endregion
    }
}
