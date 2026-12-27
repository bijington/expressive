using Expressive.Expressions;
using System.Collections;
using System.Collections.Generic;

namespace Expressive.Functions.Logical
{
    /// <summary>Tests whether a value matches any of the candidates.</summary>
    /// <syntax>In(value, candidate, ...)</syntax>
    /// <argument name="value" type="Any">The value to compare against the candidates.</argument>
    /// <argument name="candidate" type="Any" repeatable="true">A possible match or a collection of possible matches.</argument>
    /// <returns>True if a candidate matches, otherwise false.</returns>
    /// <remarks>Evaluation stops on the first match.</remarks>
    /// <example><code>In('green', 'red', 'green', 'blue')</code><expected type="Boolean">True</expected></example>
    /// <example><code>In(4, 1, 2, 3)</code><expected type="Boolean">False</expected></example>
    /// <seealso cref="IfFunction"/>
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
