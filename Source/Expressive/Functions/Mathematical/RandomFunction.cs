using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Generates a random number between two bounds.</summary>
    /// <syntax>Random(minimum, maximum)</syntax>
    /// <argument name="minimum" type="Number">The lower bound, inclusive for integer inputs.</argument>
    /// <argument name="maximum" type="Number">The upper bound, exclusive for integer inputs.</argument>
    /// <returns>An Int32 for two Int32 bounds, a Double when either bound is a Double, or null for unsupported combinations.</returns>
    /// <remarks>For two Int32 bounds the upper limit is excluded. Use Random(1, 7) for a die roll. This function is unsuitable for security-sensitive use.</remarks>
    /// <example><code>Random(1, 2)</code><expected type="Int32">1</expected></example>
    internal class RandomFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Random";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var min = EvaluationValue.Evaluate(parameters[0], variables);
            var max = EvaluationValue.Evaluate(parameters[1], variables);

            var random = new Random(DateTime.UtcNow.Millisecond);

            if (min.IsInt32 && max.IsInt32)
            {
                return EvaluationValue.From(random.Next(min.ToInt32(), max.ToInt32()));
            }
            else if (min.IsDouble || max.IsDouble)
            {
                var value = random.NextDouble();
                var typedMin = min.AsDouble();
                var scale = max.AsDouble() - typedMin;

                return EvaluationValue.From(typedMin + (scale * value));
            }

            return default;
        }

        #endregion
    }
}
