using Expressive.Expressions;
using System.Collections;
using System.Collections.Generic;

namespace Expressive.Functions.Logical
{
    internal class InFunction : TypedFunction
    {

        public override string Name
        {
            get
            {
                return "In";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 2);

            var parameter = EvaluationValue.Evaluate(parameters[0], variables);
            for (var i = 1; i < parameters.Length; i++)
            {
                var value = EvaluationValue.Evaluate(parameters[i], variables);
                if (value.Collection is ICollection items)
                {
                    foreach (var item in items)
                    {
                        if (parameter.Compare(EvaluationValue.FromObject(item), context) == 0)
                        {
                            return EvaluationValue.From(true);
                        }
                    }
                }
                else if (parameter.Compare(value, context) == 0)
                {
                    return EvaluationValue.From(true);
                }
            }

            return EvaluationValue.From(false);
        }
    }
}
