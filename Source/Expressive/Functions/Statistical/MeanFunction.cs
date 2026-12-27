using Expressive.Expressions;
using Expressive.Functions.Mathematical;
using System.Collections;
using System.Collections.Generic;

namespace Expressive.Functions.Statistical
{
    /// <summary>Divides the sum of the values by their count.</summary>
    /// <syntax>Mean(value, ...)</syntax>
    /// <argument name="value" type="Number or collection" repeatable="true">A numeric value or collection of numbers to include.</argument>
    /// <returns>The arithmetic mean as a Double, or NaN when there are no non-null values.</returns>
    /// <remarks>Null observations do not contribute to the sum or count. Use Median to reduce the influence of extreme values.</remarks>
    /// <example><code>Mean(1, 2, 6)</code><expected type="Double">3</expected></example>
    /// <example><code>Mean(1, null, 3)</code><expected type="Double">2</expected></example>
    /// <seealso cref="AverageFunction"/>
    /// <seealso cref="MedianFunction"/>
    /// <seealso cref="ModeFunction"/>
    internal class MeanFunction : TypedFunction
    {
        public override string Name => "Mean";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 1);

            return Mean(parameters, variables, context);
        }

        internal static EvaluationValue Mean(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            var count = 0;
            var result = EvaluationValue.From(0);

            foreach (var value in parameters)
            {
                var increment = 1;
                var evaluatedValue = EvaluationValue.Evaluate(value, variables);

                if (evaluatedValue.Enumerable is IEnumerable enumerable)
                {
                    var enumerableCount = 0;
                    var enumerableSum = EvaluationValue.From(0);

                    foreach (var item in enumerable)
                    {
                        if (item is null)
                        {
                            continue;
                        }

                        enumerableCount++;
                        enumerableSum = SumFunction.Add(enumerableSum, EvaluationValue.FromObject(item), context);
                    }

                    increment = enumerableCount;
                    evaluatedValue = enumerableSum;
                }
                else if (evaluatedValue.IsNull)
                {
                    continue;
                }

                result = SumFunction.Add(result, evaluatedValue, context);
                count += increment;
            }

            return EvaluationValue.From(result.AsDouble() / count);
        }
    }
}
