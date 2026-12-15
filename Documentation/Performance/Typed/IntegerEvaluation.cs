using Expressive.Expressions.Binary.Additive;
using Expressive.Expressions.Binary.Multiplicative;
using System.Collections.Generic;

namespace Expressive.Expressions.Binary
{
    public abstract partial class BinaryExpressionBase
    {
        // A null reference is a valid dynamic result, so keep a separate discriminator.
        internal readonly struct Result
        {
            private readonly object other;
            internal readonly int Integer;
            internal readonly bool IsInteger;

            internal Result(int value)
            {
                Integer = value;
                IsInteger = true;
                other = null;
            }

            internal Result(object value)
            {
                Integer = default;
                IsInteger = false;
                other = value;
            }

            internal int AsInt() => IsInteger ? Integer : (int)other;
            internal object AsObject() => IsInteger ? (object)Integer : other;
        }

        internal static Result EvaluateInteger(IExpression node, IDictionary<string, object> variables)
        {
            if ((node is AddExpression || node is MultiplyExpression || node is SubtractExpression)
                && node is BinaryExpressionBase binary
                && binary.leftHandSide != null && binary.rightHandSide != null)
            {
                var left = EvaluateInteger(binary.leftHandSide, variables);
                var right = binary.rightHandSide;
                if (left.IsInteger)
                {
                    var rhs = EvaluateInteger(right, variables);
                    if (rhs.IsInteger)
                    {
                        int a = left.Integer, b = rhs.Integer;
                        return new Result(node is AddExpression ? a + b :
                            node is MultiplyExpression ? a * b : a - b);
                    }

                    // The operand may have side effects. Never evaluate it twice.
                    right = new ConstantValueExpression(rhs.AsObject());
                }
                return Wrap(binary.EvaluateImpl(left.AsObject(), right, variables));
            }
            return Wrap(node?.Evaluate(variables));
        }

        private static Result Wrap(object value) =>
            value is int i ? new Result(i) : new Result(value);
    }
}
