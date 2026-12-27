using Expressive.Expressions;
using Expressive.Helpers;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.Mathematical
{
    /// <summary>Returns −1 for negative numbers, 0 for zero and 1 for positive numbers.</summary>
    /// <syntax>Sign(number)</syntax>
    /// <argument name="number" type="Number">The numeric value to process.</argument>
    /// <returns>An Int32 indicating the sign of the number.</returns>
    /// <example><code>Sign(-0.5)</code><expected type="Int32">-1</expected></example>
    /// <seealso cref="AbsFunction"/>
    internal class SignFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name
        {
            get
            {
                return "Sign";
            }
        }

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 1, 1);

            var operand = EvaluationValue.Evaluate(parameters[0], variables);
            if (operand.IsNumeric)
            {
                return EvaluationValue.From(Math.Sign(operand.AsDouble()));
            }

            var value = operand.ToObject();

            if (value != null)
            {
                var valueType = TypeHelper.GetTypeCode(value);

                switch (valueType)
                {
                    case TypeCode.Decimal:
                        return EvaluationValue.From(Math.Sign(Convert.ToDecimal(value)));
                    case TypeCode.Double:
                        return EvaluationValue.From(Math.Sign(Convert.ToDouble(value)));
                    case TypeCode.Int16:
                        return EvaluationValue.From(Math.Sign(Convert.ToInt16(value)));
                    case TypeCode.UInt16:
                        return EvaluationValue.From(Math.Sign(Convert.ToUInt16(value)));
                    case TypeCode.Int32:
                        return EvaluationValue.From(Math.Sign(Convert.ToInt32(value)));
                    case TypeCode.UInt32:
                        return EvaluationValue.From(Math.Sign(Convert.ToUInt32(value)));
                    case TypeCode.Int64:
                        return EvaluationValue.From(Math.Sign(Convert.ToInt64(value)));
                    case TypeCode.SByte:
                        return EvaluationValue.From(Math.Sign(Convert.ToSByte(value)));
                    case TypeCode.Single:
                        return EvaluationValue.From(Math.Sign(Convert.ToSingle(value)));
                    default:
                        break;
                }
            }

            return default;
        }

        #endregion
    }
}
