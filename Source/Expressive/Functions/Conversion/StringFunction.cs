using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Conversion
{
    internal sealed class StringFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "String";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 1);

            var value = EvaluationValue.Evaluate(parameters[0], variables);
            if (value.IsNull)
            {
                return default;
            }

            var format = parameters.Length > 1 ? EvaluationValue.Evaluate(parameters[1], variables).Text : null;
            return EvaluationValue.FromObject(format == null ? value.Format() : value.Format(format, context.CurrentCulture));
        }

        #endregion
    }
}
