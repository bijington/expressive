using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Statistical
{
    internal class MedianFunction : TypedFunction
    {
        // Keep up to four small buffers per thread for nested evaluations.
        [ThreadStatic]
        private static Stack<List<decimal>> buffers;

        public override string Name => "Median";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 1);

            var pool = buffers ?? (buffers = new Stack<List<decimal>>());
            var values = pool.Count == 0 ? new List<decimal>(parameters.Length) : pool.Pop();
            try
            {
                foreach (var parameter in parameters)
                {
                    var value = EvaluationValue.Evaluate(parameter, variables);
                    if (value.Enumerable != null)
                    {
                        foreach (var item in value.Enumerable)
                        {
                            if (item != null)
                            {
                                values.Add(Convert.ToDecimal(item));
                            }
                        }
                    }
                    else if (!value.IsNull)
                    {
                        values.Add(value.AsDecimal());
                    }
                }

                values.Sort();
                return EvaluationValue.From((values[(values.Count - 1) / 2] + values[values.Count / 2]) / 2);
            }
            finally
            {
                if (values.Capacity <= 256 && pool.Count < 4)
                {
                    values.Clear();
                    pool.Push(values);
                }
            }
        }
    }
}
