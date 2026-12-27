using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Functions.Logical
{
    /// <summary>Evaluates the condition and returns the selected branch.</summary>
    /// <syntax>If(condition, whenTrue, whenFalse)</syntax>
    /// <argument name="condition" type="Boolean">The condition that selects which expression to evaluate.</argument>
    /// <argument name="whenTrue" type="Any">The expression evaluated when the condition is true.</argument>
    /// <argument name="whenFalse" type="Any">The expression evaluated when the condition is false.</argument>
    /// <returns>The result of the selected expression, including its type or null.</returns>
    /// <remarks>Only the chosen branch runs. A variable in the other branch can be absent at evaluation time. Both branches still need valid syntax.</remarks>
    /// <example><code>If(false, [Missing], 42)</code><expected type="Int32">42</expected></example>
    /// <example><code>If(2 &gt; 1, 10, 20)</code><expected type="Int32">10</expected></example>
    /// <seealso cref="InFunction"/>
    internal class IfFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "If";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 3, 3);

            bool condition = EvaluationValue.Evaluate(parameters[0], variables).ToBoolean();

            return EvaluationValue.Evaluate(parameters[condition ? 1 : 2], variables);
        }

        #endregion
    }
}
