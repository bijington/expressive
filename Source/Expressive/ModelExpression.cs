using System.Collections.Generic;

namespace Expressive
{
    /// <summary>Supplies scalar variables directly from a model without inspecting its members.</summary>
    public interface IExpressiveModel
    {
        /// <summary>Looks up a name without brackets. Return false for a missing variable, or true with default for null.</summary>
        bool TryGetValue(string name, out ExpressiveValue value);
    }

}

namespace Expressive.Typed
{
    /// <summary>Evaluates an expression using a model that controls variable names and case sensitivity.</summary>
    public sealed class Expression<TModel, TResult> where TModel : IExpressiveModel
    {
        private readonly TypedEvaluator<TModel, TResult> evaluator;

        /// <summary>Creates an expression with lazy model lookups.</summary>
        public Expression(string expression, ExpressiveOptions options = ExpressiveOptions.None)
            : this(expression, new Context(options))
        {
        }

        /// <summary>Creates an expression using the supplied context and its registered extensions.</summary>
        public Expression(string expression, Context context)
        {
            this.evaluator = new TypedEvaluator<TModel, TResult>(new Expression(expression, context), Lookup);
        }

        // Keep the receiver generic. Converting a struct to IExpressiveModel here would box it.
        private static bool Lookup(TModel model, string name, out ExpressiveValue value) =>
            model.TryGetValue(name, out value);

        /// <summary>Gets all variable names, including variables in branches that may never run.</summary>
        public IReadOnlyCollection<string> ReferencedVariables => this.evaluator.ReferencedVariables;

        /// <summary>Evaluates with the supplied model, reading only variables used by the selected branches.</summary>
        public TResult Evaluate(TModel model) => this.evaluator.Evaluate(model);
    }
}
