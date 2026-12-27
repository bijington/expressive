using System;
using System.Collections.Generic;

namespace Expressive.Expressions
{
    internal class FunctionExpression : ITypedExpression
    {
        private readonly Func<IExpression[], IDictionary<string, object>, object> function;
        private readonly Functions.TypedFunction typed;
        private readonly Context context;
        private readonly IExpression[] parameters;

        internal FunctionExpression(string name, Func<IExpression[], IDictionary<string, object>, object> function, IExpression[] parameters, Functions.TypedFunction typed = null, Context context = null)
        {
            if (name is null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            this.typed = typed;
            this.context = context;
            this.function = function;
            this.parameters = parameters;
        }

        public EvaluationValue EvaluateValue(IDictionary<string, object> variables) =>
            this.typed == null ? EvaluationValue.FromObject(this.Evaluate(variables))
                : this.typed.EvaluateValue(this.parameters, variables, this.context);

        #region IExpression Members

        public object Evaluate(IDictionary<string, object> variables)
        {
            return this.typed == null
                ? this.function(this.parameters, TypedVariables.ForExtension(variables))
                : this.typed.EvaluateValue(this.parameters, variables, this.context).ToObject();
        }

        #endregion
    }
}
