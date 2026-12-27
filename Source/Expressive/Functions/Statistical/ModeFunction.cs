using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Statistical
{
    /// <summary>Returns the most frequent value.</summary>
    /// <syntax>Mode(value, ...)</syntax>
    /// <argument name="value" type="Any" repeatable="true">A value or collection of observations to count.</argument>
    /// <returns>The most frequent value in its original type.</returns>
    /// <remarks>When frequencies tie, the first value encountered wins.</remarks>
    /// <example><code>Mode(3, 2, 2, 3)</code><expected type="Int32">3</expected></example>
    /// <example><code>Mode(1, 2, 2)</code><expected type="Int32">2</expected></example>
    /// <seealso cref="MeanFunction"/>
    /// <seealso cref="AverageFunction"/>
    /// <seealso cref="MedianFunction"/>
    internal class ModeFunction : TypedFunction
    {
        // Keep up to four small buffers per thread for nested evaluations.
        [ThreadStatic]
        private static Stack<Dictionary<ExpressiveValue, Frequency>> buffers;

        private struct Frequency
        {
            internal int Count;
            internal int First;
        }

        public override string Name => "Mode";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 1);

            var pool = buffers ?? (buffers = new Stack<Dictionary<ExpressiveValue, Frequency>>());
            var counts = pool.Count == 0 ? new Dictionary<ExpressiveValue, Frequency>() : pool.Pop();
            try
            {
                foreach (var parameter in parameters)
                {
                    var value = EvaluationValue.Evaluate(parameter, variables);
                    if (value.Enumerable != null)
                    {
                        foreach (var item in value.Enumerable)
                        {
                            Add(counts, EvaluationValue.FromObject(item));
                        }
                    }
                    else
                    {
                        Add(counts, value);
                    }
                }

                if (counts.Count == 0)
                {
                    throw new InvalidOperationException("Sequence contains no elements");
                }

                var best = default(Frequency);
                var result = default(ExpressiveValue);
                foreach (var pair in counts)
                {
                    var current = pair.Value;
                    if (current.Count > best.Count || (current.Count == best.Count && current.First < best.First))
                    {
                        best = current;
                        result = pair.Key;
                    }
                }
                return result.Value;
            }
            finally
            {
                if (counts.Count <= 256 && pool.Count < 4)
                {
                    counts.Clear();
                    pool.Push(counts);
                }
            }
        }

        private static void Add(Dictionary<ExpressiveValue, Frequency> counts, EvaluationValue value)
        {
            var key = new ExpressiveValue(value);
            if (!counts.TryGetValue(key, out var frequency))
            {
                frequency.First = counts.Count;
            }

            frequency.Count++;
            counts[key] = frequency;
        }
    }
}
