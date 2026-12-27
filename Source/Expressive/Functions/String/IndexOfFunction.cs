using Expressive.Expressions;
using System;
using System.Collections.Generic;

namespace Expressive.Functions.String
{
    /// <summary>Finds the first match at or after an optional zero-based starting position.</summary>
    /// <syntax>IndexOf(text, value, [start])</syntax>
    /// <argument name="text" type="String or collection">The source text or sequence to search.</argument>
    /// <argument name="value" type="Any">The substring or collection element to find.</argument>
    /// <argument name="start" type="Integer" optional="true">The zero-based position where a text search begins. Defaults to zero.</argument>
    /// <returns>The zero-based index as an Int32, −1 if absent, or null for a null source.</returns>
    /// <remarks>For text the returned index is relative to the original string. For a collection the search begins at the first element.</remarks>
    /// <example><code>IndexOf('banana', 'na', 3)</code><expected type="Int32">4</expected></example>
    /// <example><code>IndexOf('abc', 'z')</code><expected type="Int32">-1</expected></example>
    /// <seealso cref="StartsWithFunction"/>
    /// <seealso cref="EndsWithFunction"/>
    /// <seealso cref="ContainsFunction"/>
    /// <seealso cref="RegexFunction"/>
    internal class IndexOfFunction : TypedFunction
    {
        #region FunctionBase Members

        public override string Name => "IndexOf";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, -1, 2);

            var source = EvaluationValue.Evaluate(parameters[0], variables);
            if (source.IsNull)
            {
                return default;
            }

            if (source.Text is string text)
            {
                var match = EvaluationValue.Evaluate(parameters[1], variables);
                if (match.IsNull)
                {
                    return default;
                }

                var search = match.Format();
                var start = parameters.Length > 2 ? EvaluationValue.Evaluate(parameters[2], variables).ToInt32() : 0;
                return EvaluationValue.From(text.IndexOf(search, start, context.EqualityStringComparison));
            }

            if (source.Enumerable != null)
            {
                var match = EvaluationValue.Evaluate(parameters[1], variables);
                int index = 0;
                foreach (var item in source.Enumerable)
                {
                    var current = item is IExpression expression
                        ? EvaluationValue.Evaluate(expression, variables)
                        : EvaluationValue.FromObject(item);
                    if (current.Text is string inner
                        ? inner.Equals(match.Text, context.EqualityStringComparison)
                        : !current.IsNull && match.SameValue(current))
                    {
                        return EvaluationValue.From(index);
                    }

                    index++;
                }
                return EvaluationValue.From(-1);
            }

            if (source.Reference != null && !(source.Reference is IComparable))
            {
                return EvaluationValue.From(-1);
            }

            var candidate = EvaluationValue.Evaluate(parameters[1], variables);
            return EvaluationValue.From(source.MatchesExact(candidate) ? 0 : -1);
        }

        #endregion
    }
}
