using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Conversion
{
    internal sealed class IntegerFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Integer";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            var value = EvaluationValue.Evaluate(parameters[0], variables);
            return value.IsNull ? value : EvaluationValue.From(value.ToInt32(context.CurrentCulture));
        }

        #endregion
    }
}
