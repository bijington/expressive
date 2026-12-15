using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Date
{
    internal sealed class MillisecondsBetweenFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "MillisecondsBetween";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var startObject = EvaluationValue.Evaluate(parameters[0], variables);
            var endObject = EvaluationValue.Evaluate(parameters[1], variables);

            if (startObject.IsNull || endObject.IsNull)
            {
                return default;
            }

            var start = startObject.AsDateTime(context.CurrentCulture);
            var end = endObject.AsDateTime(context.CurrentCulture);

            return EvaluationValue.From((end - start).TotalMilliseconds);
        }

        #endregion
    }
}
