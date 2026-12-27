using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Statistical
{
    /// <summary>Returns the middle of the sorted values.</summary>
    /// <syntax>Median(value, ...)</syntax>
    /// <argument name="value" type="Number or collection" repeatable="true">A numeric value or collection of numbers to include.</argument>
    /// <returns>The middle value or the mean of the middle pair as a Decimal.</returns>
    /// <remarks>For an even number of observations the two middle values are averaged.</remarks>
    /// <example><code>Median(9, 1, 4)</code><expected type="Decimal">4</expected></example>
    /// <example><code>Median(2, 4, 6, 8)</code><expected type="Decimal">5</expected></example>
    /// <seealso cref="MeanFunction"/>
    /// <seealso cref="AverageFunction"/>
    /// <seealso cref="ModeFunction"/>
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
