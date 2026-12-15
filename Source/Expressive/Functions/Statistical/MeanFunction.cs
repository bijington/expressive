using Expressive.Expressions;
using Expressive.Functions.Mathematical;
using System.Collections;
using System.Collections.Generic;

namespace Expressive.Functions.Statistical
{
    internal class MeanFunction : TypedFunction
    {
        public override string Name => "Mean";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 1);

            return Mean(parameters, variables);
        }

        internal static EvaluationValue Mean(IExpression[] parameters, IDictionary<string, object> variables)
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
                        enumerableSum = SumFunction.Add(enumerableSum, EvaluationValue.FromObject(item));
                    }

                    increment = enumerableCount;
                    evaluatedValue = enumerableSum;
                }
                else if (evaluatedValue.IsNull)
                {
                    continue;
                }

                result = SumFunction.Add(result, evaluatedValue);
                count += increment;
            }

            return EvaluationValue.From(result.AsDouble() / count);
        }
    }
}
