using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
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
