using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Statistical
{
    internal class AverageFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Average";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 1);

            return MeanFunction.Mean(parameters, variables);
        }

        #endregion
    }
}
