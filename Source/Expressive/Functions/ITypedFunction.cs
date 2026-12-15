using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions
{
    /// <summary>A reusable function with lazy arguments and a scalar result.</summary>
    public interface ITypedFunction
    {
        /// <summary>Gets the name used in expression text.</summary>
        string Name
        {
            get;
        }

        /// <summary>Evaluates this call. Only accessed arguments are evaluated.</summary>
        ExpressiveValue Evaluate(ExpressionArguments arguments);
    }

    internal sealed class CallbackFunction : TypedFunction
    {
        private readonly ExpressionCallback callback;

        internal CallbackFunction(string name, ExpressionCallback callback)
        {
            this.Name = name;
            this.callback = callback;
        }

        public override string Name
        {
            get;
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context) =>
            this.callback(new ExpressionArguments(parameters, variables)).Value;
    }
}
