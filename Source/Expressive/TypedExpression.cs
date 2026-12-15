using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using LinqExpression = System.Linq.Expressions.Expression;

namespace Expressive
{
    /// <summary>Evaluates an expression with mixed scalar variables and a typed result.</summary>
    public sealed class Expression<TResult>
    {
        private readonly TypedEvaluator<IReadOnlyDictionary<string, ExpressiveValue>, TResult> evaluator;

        /// <summary>Creates an expression. Variable lookup uses the supplied dictionary's comparer.</summary>
        public Expression(string expression, ExpressiveOptions options = ExpressiveOptions.None)
        {
            this.evaluator = new TypedEvaluator<IReadOnlyDictionary<string, ExpressiveValue>, TResult>(
                new Expression(expression, options), Lookup);
        }

        private static bool Lookup(IReadOnlyDictionary<string, ExpressiveValue> variables, string name, out ExpressiveValue value)
        {
            if (variables != null) return variables.TryGetValue(name, out value);
            value = default;
            return false;
        }

        /// <summary>Evaluates using the current variable values.</summary>
        public TResult Evaluate(IReadOnlyDictionary<string, ExpressiveValue> variables = null) =>
            this.evaluator.Evaluate(variables);
    }

    /// <summary>Evaluates an expression against the public scalar properties of a model.</summary>
    public sealed class Expression<TModel, TResult>
    {
        private readonly Dictionary<string, Func<TModel, ExpressiveValue>> getters;
        private readonly TypedEvaluator<TModel, TResult> evaluator;

        /// <summary>Compiles accessors for referenced properties without reading their values.</summary>
        public Expression(string expression, ExpressiveOptions options = ExpressiveOptions.None)
        {
            var context = new Context(options);
            var parsed = new Expression(expression, context);
            this.getters = new Dictionary<string, Func<TModel, ExpressiveValue>>(context.ParsingStringComparer);
            var names = new HashSet<string>(parsed.ReferencedVariables, context.ParsingStringComparer);
            foreach (var property in typeof(TModel).GetRuntimeProperties())
            {
                var getter = property.GetMethod;
                if (!names.Contains(property.Name) || getter == null || !getter.IsPublic ||
                    getter.IsStatic || property.GetIndexParameters().Length != 0) continue;

                var input = LinqExpression.Parameter(typeof(TModel), "model");
                var read = LinqExpression.Property(input, property);
                var value = LinqExpression.Convert(read, typeof(ExpressiveValue));
                this.getters.Add(property.Name, LinqExpression.Lambda<Func<TModel, ExpressiveValue>>(value, input).Compile());
            }
            this.evaluator = new TypedEvaluator<TModel, TResult>(parsed, this.Lookup);
        }

        private bool Lookup(TModel model, string name, out ExpressiveValue value)
        {
            if (this.getters.TryGetValue(name, out var read))
            {
                value = read(model);
                return true;
            }
            value = default;
            return false;
        }

        /// <summary>Reads properties only when the expression needs them.</summary>
        public TResult Evaluate(TModel model) => this.evaluator.Evaluate(model);
    }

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
            internal T Model { get; set; }

            internal Input(VariableLookup<T> lookup) => this.lookup = lookup;

            internal override bool TryRead(string name, out ExpressiveValue value) =>
                this.lookup(this.Model, name, out value);
        }
    }

    internal abstract class TypedVariables : VariableProviderDictionary
    {
        protected TypedVariables() : base(null) { }

        // Extensions may retain their dictionary after Evaluate returns.
        internal bool Exposed { get; private set; }

        internal static IDictionary<string, object> ForExtension(IDictionary<string, object> variables)
        {
            if (variables is TypedVariables typed) typed.Exposed = true;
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
