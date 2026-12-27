using Expressive.Expressions;
using Expressive.Helpers;
using System.Collections;
using System.Collections.Generic;

namespace Expressive.Functions.Relational
{
    /// <summary>Returns the smallest of the supplied values.</summary>
    /// <syntax>Min(value, ...)</syntax>
    /// <argument name="value" type="Comparable" repeatable="true">A value or collection of values to compare.</argument>
    /// <returns>The smallest value, retaining the selected value’s type.</returns>
    /// <example><code>Min(4, -2, 8)</code><expected type="Int32">-2</expected></example>
    /// <seealso cref="MaxFunction"/>
    internal class MinFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "Min";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 1);

            var result = EvaluationValue.Evaluate(parameters[0], variables);

            if (result.Enumerable is IEnumerable enumerableResult)
            {
                result = EvaluationValue.FromObject(Min(enumerableResult, context));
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
                    evaluatedValue = EvaluationValue.FromObject(Min(enumerable, context));
                }

                result = result.Compare(evaluatedValue, context) < 0
                    ? result
                    : evaluatedValue;

                // Null means we should bail out.
                if (result.IsNull)
                {
                    return default;
                }
            }

            return result;
        }

        #endregion

        private static object Min(IEnumerable enumerable, Context context)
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

                enumerableResult = Comparison.CompareUsingMostPreciseType(enumerableResult, item, context) < 0
                    ? enumerableResult
                    : item;
            }

            return enumerableResult;
        }
    }
}
