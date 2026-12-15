using Expressive.Exceptions;
using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive
{
    /// <summary>Evaluates a custom function or operator without boxing its scalar result.</summary>
    public delegate ExpressiveValue ExpressionCallback(ExpressionArguments arguments);

    /// <summary>
    /// A lazy view of the current call. Each call to Evaluate reads the argument again.
    /// Store a value in a local if it is needed more than once.
    /// </summary>
#pragma warning disable CA1815 // A stack-only argument view cannot be boxed or compared as an object.
    public readonly ref struct ExpressionArguments
#pragma warning restore CA1815
    {
        private readonly IExpression[] expressions;
        private readonly IDictionary<string, object> variables;

        internal ExpressionArguments(IExpression[] expressions, IDictionary<string, object> variables)
        {
            this.expressions = expressions;
            this.variables = variables;
        }

        /// <summary>Gets the number of arguments without evaluating them.</summary>
        public int Count => this.expressions?.Length ?? 0;

        /// <summary>Evaluates one argument by its zero-based position.</summary>
        public ExpressiveValue Evaluate(int index)
        {
            if (index < 0 || index >= this.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            var expression = this.expressions[index];
            if (expression is null)
            {
                throw new MissingParticipantException("The argument is missing.");
            }

            return new ExpressiveValue(EvaluationValue.Evaluate(expression, this.variables));
        }

        /// <summary>Evaluates one argument and casts its result to the requested type.</summary>
        public T Evaluate<T>(int index) => this.Evaluate(index).Get<T>();

        /// <summary>Checks the number of arguments before any are evaluated.</summary>
        public void RequireCount(int expected)
        {
            if (expected < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(expected));
            }

            if (this.Count != expected)
            {
                throw new ParameterCountMismatchException($"Expected {expected} argument(s), received {this.Count}.");
            }
        }

        /// <summary>Looks up a variable by name without brackets. A supplied null is a successful lookup.</summary>
        public bool TryGetVariable(string name, out ExpressiveValue value)
        {
            if (name is null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            return VariableExpression.TryRead(this.variables, name, out value);
        }
    }
}
