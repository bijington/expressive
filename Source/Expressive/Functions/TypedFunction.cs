using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions
{
    // Built-ins receive the variables for this call, including nested calls.
    internal abstract class TypedFunction : FunctionBase
    {
        public sealed override object Evaluate(IExpression[] parameters, Context context) =>
            this.EvaluateValue(parameters, this.Variables, context).ToObject();

        internal abstract EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context);
    }
}
