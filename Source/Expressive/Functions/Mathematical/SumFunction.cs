using Expressive.Expressions;
using Expressive.Helpers;
using System.Collections;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Adds the supplied values. A collection input contributes its elements.</summary>
    /// <syntax>Sum(value, ...)</syntax>
    /// <argument name="value" type="Number or collection" repeatable="true">A numeric value or collection of numbers to include.</argument>
    /// <returns>The total, with the numeric type determined by the operands.</returns>
    /// <remarks>Null values contribute zero.</remarks>
    /// <example><code>Sum(10, 20, 30)</code><expected type="Int32">60</expected></example>
    /// <example><code>Sum(1, null, 3)</code><expected type="Int32">4</expected></example>
    /// <seealso cref="CountFunction"/>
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
                        value = Add(value, EvaluationValue.FromObject(item), context);
                    }
                }
                result = Add(result, value, context);
            }
            return result;
        }

        internal static EvaluationValue Add(EvaluationValue left, EvaluationValue right, Context context)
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
                ? left.Calculate(EvaluationValue.Operation.Add, right, context.CheckedArithmetic)
                : EvaluationValue.FromObject(context.CheckedArithmetic
                    ? Numbers.CheckedAdd(left.ToObject(), right.ToObject())
                    : Numbers.Add(left.ToObject(), right.ToObject()));
        }

        #endregion
    }
}
