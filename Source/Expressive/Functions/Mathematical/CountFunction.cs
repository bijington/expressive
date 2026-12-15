using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    internal class CountFunction : TypedFunction
    {
        #region FunctionBase Members

        /// <inheritdoc />
        public override string Name => "Count";

        /// <inheritdoc />
        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 1);

            var count = 0;

            foreach (var value in parameters)
            {
                var collection = EvaluationValue.Evaluate(value, variables).Collection;
                count += collection?.Count ?? 1;
            }

            return EvaluationValue.From(count);
        }

        #endregion
    }
}
