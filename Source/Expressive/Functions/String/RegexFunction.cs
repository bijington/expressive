using Expressive.Expressions;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Expressive.Functions.String
{
    /// <summary>Tests whether a .NET regular expression matches the input.</summary>
    /// <syntax>Regex(text, pattern)</syntax>
    /// <argument name="text" type="String">The source text.</argument>
    /// <argument name="pattern" type="String">The .NET regular expression to match.</argument>
    /// <returns>True if the pattern matches anywhere in the text, otherwise false.</returns>
    /// <remarks>Anchor a pattern with ^ and $ when it should match a full line.</remarks>
    /// <example><code>Regex('AB42', '^[A-Z]{2}[0-9]+$')</code><expected type="Boolean">True</expected></example>
    /// <seealso cref="StartsWithFunction"/>
    /// <seealso cref="EndsWithFunction"/>
    /// <seealso cref="ContainsFunction"/>
    /// <seealso cref="IndexOfFunction"/>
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
