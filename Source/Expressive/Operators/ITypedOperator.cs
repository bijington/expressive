using Expressive.Exceptions;
using Expressive.Expressions;
using System.Collections.Generic;

namespace Expressive.Operators
{
    /// <summary>A prefix unary or infix binary operator with lazy scalar operands.</summary>
    public interface ITypedOperator
    {
        /// <summary>Gets the token that identifies this operator.</summary>
        string Tag
        {
            get;
        }

        /// <summary>Gets the binding precedence of this operator.</summary>
        OperatorPrecedence Precedence
        {
            get;
        }

        /// <summary>Gets the number of operands, one for prefix or two for infix.</summary>
        int OperandCount
        {
            get;
        }

        /// <summary>Evaluates this operation. Binary operands are ordered left, then right.</summary>
        ExpressiveValue Evaluate(ExpressionArguments arguments);
    }

    internal sealed class CallbackOperator : OperatorBase
    {
        private readonly OperatorPrecedence precedence;
        private readonly ExpressionCallback callback;
        internal bool IsPrefix
        {
            get;
        }

        internal CallbackOperator(string tag, OperatorPrecedence precedence, ExpressionCallback callback, int operandCount)
        {
            this.Tags = new[] { tag };
            this.precedence = precedence;
            this.callback = callback;
            this.IsPrefix = operandCount == 1;
        }

        public override IEnumerable<string> Tags
        {
            get;
        }

        public override OperatorPrecedence GetPrecedence(Token previousToken) => this.precedence;

        public override IExpression BuildExpression(Token previousToken, IExpression[] expressions, Context context)
        {
            if (this.IsPrefix)
            {
                if (expressions[0] != null)
                {
                    throw new MissingParticipantException("A prefix operator cannot have a left operand.");
                }

                expressions = new[] { expressions[1] };
            }
            return new Operation(this.callback, expressions);
        }

        private sealed class Operation : ITypedExpression
        {
            private readonly ExpressionCallback callback;
            private readonly IExpression[] operands;

            internal Operation(ExpressionCallback callback, IExpression[] operands)
            {
                this.callback = callback;
                this.operands = operands;
            }

            public EvaluationValue EvaluateValue(IDictionary<string, object> variables)
            {
                if (this.operands[0] is null || (this.operands.Length == 2 && this.operands[1] is null))
                {
                    throw new MissingParticipantException("The operator is missing an operand.");
                }

                return this.callback(new ExpressionArguments(this.operands, variables)).Value;
            }

            public object Evaluate(IDictionary<string, object> variables) => this.EvaluateValue(variables).ToObject();
        }
    }
}
