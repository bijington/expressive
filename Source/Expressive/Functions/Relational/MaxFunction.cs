using Expressive.Expressions;
using Expressive.Helpers;
using System.Collections;
using System.Collections.Generic;

namespace Expressive.Functions.Relational
{
    /// <summary>Returns the largest of the supplied values.</summary>
    /// <syntax>Max(value, ...)</syntax>
    /// <argument name="value" type="Comparable" repeatable="true">A value or collection of values to compare.</argument>
    /// <returns>The largest value, retaining the selected value’s type.</returns>
    /// <example><code>Max(4, -2, 8)</code><expected type="Int32">8</expected></example>
    /// <seealso cref="MinFunction"/>
    internal class MaxFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Max";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 1);

            var result = EvaluationValue.Evaluate(parameters[0], variables);

            if (result.Enumerable is IEnumerable enumerableResult)
            {
                result = EvaluationValue.FromObject(Max(enumerableResult, context));
            }

            // Null means we should bail out.
            if (result.IsNull)
            {
                return default;
            }

            // Skip the first item in the list as it has already been evaluated.
            for (int i = 1; i < parameters.Length; i++)
            {
                var evaluatedValue = EvaluationValue.Evaluate(parameters[i], variables);

                if (evaluatedValue.Enumerable is IEnumerable enumerable)
                {
                    evaluatedValue = EvaluationValue.FromObject(Max(enumerable, context));
                }

                // Null means we should bail out.
                if (evaluatedValue.IsNull)
                {
                    return default;
                }

                result = result.Compare(evaluatedValue, context) > 0
                    ? result
                    : evaluatedValue;
            }

            return result;
        }

        #endregion

        #region Private Methods

        private static object Max(IEnumerable enumerable, Context context)
        {
            object enumerableResult = null;

            foreach (var item in enumerable)
            {
                // Null means we should bail out.
                if (item is null)
                {
                    return null;
                }

                if (enumerableResult is null)
                {
                    enumerableResult = item;
                    continue;
                }

                enumerableResult = Comparison.CompareUsingMostPreciseType(enumerableResult, item, context) > 0
                    ? enumerableResult
                    : item;
            }

            return enumerableResult;
        }

        #endregion
    }
}
