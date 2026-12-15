using Expressive.Expressions;
using Expressive.Helpers;
using System.Collections;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    internal class SumFunction : TypedFunction
    {
        #region IFunction Members

        public override string Name
        {
            get
            {
                return "Sum";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 1);

            var result = EvaluationValue.From(0);
            foreach (var parameter in parameters)
            {
                var value = EvaluationValue.Evaluate(parameter, variables);
                if (value.Enumerable is IEnumerable items)
                {
                    value = EvaluationValue.From(0);
                    foreach (var item in items)
                    {
                        value = Add(value, EvaluationValue.FromObject(item));
                    }
                }
                result = Add(result, value);
            }
            return result;
        }

        internal static EvaluationValue Add(EvaluationValue left, EvaluationValue right)
        {
            if (left.IsNull)
            {
                left = EvaluationValue.From(0);
            }

            if (right.IsNull)
            {
                right = EvaluationValue.From(0);
            }

            return left.IsNumeric && right.IsNumeric
                ? left.Calculate(EvaluationValue.Operation.Add, right)
                : EvaluationValue.FromObject(Numbers.Add(left.ToObject(), right.ToObject()));
        }

        #endregion
    }
}
