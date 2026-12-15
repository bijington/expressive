using Expressive.Expressions;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Expressive.Functions.String
{
    internal class RegexFunction : TypedFunction
    {
        // Keep only the last pattern. Inline case-insensitive options depend on the current culture.
        private volatile CachedPattern last;

        private sealed class CachedPattern
        {
            internal readonly CultureInfo Culture = CultureInfo.CurrentCulture;
            internal readonly Regex Regex;

            internal CachedPattern(string pattern) => this.Regex = new Regex(pattern);
        }

        public override string Name => "Regex";

        internal override EvaluationValue EvaluateValue(IExpression[] parameters, IDictionary<string, object> variables, Context context)
        {
            this.ValidateParameterCount(parameters, 2, 2);

            var pattern = EvaluationValue.Evaluate(parameters[1], variables).Text;
            var cached = this.last;
            if (cached == null || cached.Regex.ToString() != pattern || cached.Culture != CultureInfo.CurrentCulture)
            {
                cached = new CachedPattern(pattern);
                this.last = cached;
            }
            return EvaluationValue.From(cached.Regex.IsMatch(EvaluationValue.Evaluate(parameters[0], variables).Text));
        }
    }
}
