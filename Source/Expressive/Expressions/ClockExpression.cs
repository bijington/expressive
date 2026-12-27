using System;
using System.Collections.Generic;

namespace Expressive.Expressions
{
    internal sealed class ClockExpression : ITypedExpression
    {
        internal static readonly ClockExpression Now = new ClockExpression(false);
        internal static readonly ClockExpression Today = new ClockExpression(true);

        private readonly bool dateOnly;

        private ClockExpression(bool dateOnly) => this.dateOnly = dateOnly;

        public EvaluationValue EvaluateValue(IDictionary<string, object> variables) =>
            EvaluationValue.From(this.dateOnly ? DateTime.Today : DateTime.Now);

        public object Evaluate(IDictionary<string, object> variables) => this.EvaluateValue(variables).ToObject();
    }
}
