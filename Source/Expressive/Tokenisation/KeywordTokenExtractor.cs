using System;
using System.Collections.Generic;
using System.Linq;

namespace Expressive.Tokenisation
{
    internal sealed class KeywordTokenExtractor : ITokenExtractor
    {
        // Resolve the current snapshot on each lookup so an existing parser sees registration changes.
        internal static readonly KeywordTokenExtractor Functions = new KeywordTokenExtractor(c => c.FunctionNames);
        internal static readonly KeywordTokenExtractor Operators = new KeywordTokenExtractor(c => c.OperatorNames);

        private readonly Func<Context, string[]> getKeywords;

        private KeywordTokenExtractor(Func<Context, string[]> getKeywords) => this.getKeywords = getKeywords;

        public KeywordTokenExtractor(IEnumerable<string> keywords)
        {
            if (keywords is null)
            {
                throw new ArgumentNullException(nameof(keywords));
            }

            var names = keywords.ToArray();
            this.getKeywords = _ => names;
        }

        public Token ExtractToken(string expression, int currentIndex, Context context)
        {
            var comparison = context.ParsingStringComparison;
            int remaining = expression.Length - currentIndex;
            foreach (var name in this.getKeywords(context))
            {
                if (name.Length == 0 || name.Length > remaining ||
                    (comparison == StringComparison.Ordinal && expression[currentIndex] != name[0]) ||
                    string.Compare(expression, currentIndex, name, 0, name.Length, comparison) != 0)
                {
                    continue;
                }

                // Case-insensitive matches must retain the original spelling for diagnostics and custom operators.
                return new Token(comparison == StringComparison.Ordinal ? name : expression.Substring(currentIndex, name.Length), currentIndex);
            }

            return null;
        }
    }
}
