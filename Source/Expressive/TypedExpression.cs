using System.Collections.Generic;
using System.Threading;

namespace Expressive.Typed
{
    /// <summary>Evaluates an expression with mixed scalar variables and a typed result.</summary>
    public sealed class Expression<TResult>
    {
        private readonly TypedEvaluator<IReadOnlyDictionary<string, ExpressiveValue>, TResult> evaluator;

        /// <summary>Creates an expression. Variable lookup uses the supplied dictionary's comparer.</summary>
        public Expression(string expression, ExpressiveOptions options = ExpressiveOptions.None)
            : this(expression, new Context(options))
        {
        }

        /// <summary>Creates an expression using the supplied context and its registered extensions.</summary>
        public Expression(string expression, Context context)
        {
            this.evaluator = new TypedEvaluator<IReadOnlyDictionary<string, ExpressiveValue>, TResult>(
                new Expression(expression, context), Lookup);
        }

        private static bool Lookup(IReadOnlyDictionary<string, ExpressiveValue> variables, string name, out ExpressiveValue value)
        {
            if (variables != null)
            {
                return variables.TryGetValue(name, out value);
            }

            value = default;
            return false;
        }

        /// <summary>Gets all variable names, including variables in branches that may never run.</summary>
        public IReadOnlyCollection<string> ReferencedVariables => this.evaluator.ReferencedVariables;

        /// <summary>Evaluates using the current variable values.</summary>
        public TResult Evaluate(IReadOnlyDictionary<string, ExpressiveValue> variables = null) =>
            this.evaluator.Evaluate(variables);
    }

}

namespace Expressive
{
    internal delegate bool VariableLookup<T>(T input, string name, out ExpressiveValue value);

    internal sealed class TypedEvaluator<T, TResult>
    {
        private readonly Expression expression;
        private readonly VariableLookup<T> lookup;
        private Input cached;

        internal TypedEvaluator(Expression expression, VariableLookup<T> lookup)
        {
            this.expression = expression;
            this.lookup = lookup;
        }

        internal IReadOnlyCollection<string> ReferencedVariables => this.expression.ReferencedVariables;

        internal TResult Evaluate(T input)
        {
            // A recursive call needs its own input. Never retain a caller's model between calls.
            var variables = Interlocked.Exchange(ref this.cached, null) ?? new Input(this.lookup);
            variables.Model = input;
            try
            {
                return this.expression.Evaluate<TResult>(variables);
            }
            finally
            {
                if (!variables.Exposed)
                {
                    variables.Model = default;
                    Interlocked.Exchange(ref this.cached, variables);
                }
            }
        }

        private sealed class Input : TypedVariables
        {
            private readonly VariableLookup<T> lookup;
            internal T Model
            {
                get; set;
            }

            internal Input(VariableLookup<T> lookup) => this.lookup = lookup;

            internal override bool TryRead(string name, out ExpressiveValue value) =>
                this.lookup(this.Model, name, out value);
        }
    }

    internal abstract class TypedVariables : VariableProviderDictionary
    {
        protected TypedVariables() : base(null) { }

        // Extensions may retain their dictionary after Evaluate returns.
        internal bool Exposed
        {
            get; private set;
        }

        internal static IDictionary<string, object> ForExtension(IDictionary<string, object> variables)
        {
            if (variables is TypedVariables typed)
            {
                typed.Exposed = true;
            }

            return variables;
        }

        internal abstract bool TryRead(string name, out ExpressiveValue value);

        public override bool TryGetValue(string key, out object value)
        {
            var found = this.TryRead(key, out var scalar);
            value = scalar.Value.ToObject();
            return found;
        }
    }
}
