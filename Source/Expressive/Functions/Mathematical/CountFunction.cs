using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Counts each scalar once and each collection by its item count.</summary>
    /// <syntax>Count(value, ...)</syntax>
    /// <argument name="value" type="Any" repeatable="true">A scalar or collection to count.</argument>
    /// <returns>The total number of items as an Int32.</returns>
    /// <remarks>Repeated values are counted separately.</remarks>
    /// <example><code>Count(1, 1, 2)</code><expected type="Int32">3</expected></example>
    /// <seealso cref="SumFunction"/>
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
