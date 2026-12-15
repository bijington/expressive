namespace Expressive
{
    /// <summary>Supplies scalar variables directly from a model without inspecting its members.</summary>
    public interface IExpressiveModel
    {
        /// <summary>Looks up a name without brackets. Return false for a missing variable, or true with default for null.</summary>
        bool TryGetValue(string name, out ExpressiveValue value);
    }

    /// <summary>Evaluates an expression using a model that controls variable names and case sensitivity.</summary>
    public sealed class Expression<TModel, TResult> where TModel : IExpressiveModel
    {
        private readonly TypedEvaluator<TModel, TResult> evaluator;

        /// <summary>Creates an expression with lazy model lookups.</summary>
        public Expression(string expression, ExpressiveOptions options = ExpressiveOptions.None)
        {
            this.evaluator = new TypedEvaluator<TModel, TResult>(new Expression(expression, options), Lookup);
        }

        // Keep the receiver generic. Converting a struct to IExpressiveModel here would box it.
        private static bool Lookup(TModel model, string name, out ExpressiveValue value) =>
            model.TryGetValue(name, out value);

        /// <summary>Evaluates with the supplied model, reading only variables used by the selected branches.</summary>
        public TResult Evaluate(TModel model) => this.evaluator.Evaluate(model);
    }
}
