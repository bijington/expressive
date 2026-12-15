using System.Collections.Generic;
using System.Linq;

namespace Expressive.Tokenisation
{
    internal sealed class Tokeniser
    {
        #region Fields

        private readonly Context context;
        private readonly ITokenExtractor[] tokenExtractors;

        #endregion

        #region Constructors

        public Tokeniser(Context context, IEnumerable<ITokenExtractor> tokenExtractors)
        {
            this.context = context;

            this.tokenExtractors = tokenExtractors as ITokenExtractor[] ?? tokenExtractors.ToArray();
        }

        #endregion

        #region Internal Methods

        internal IList<Token> Tokenise(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                return null;
            }

            var tokens = new List<Token>();
            int unknownStart = -1;
            int index = 0;
            while (index < expression.Length)
            {
                Token token = null;
                foreach (var extractor in this.tokenExtractors)
                {
                    token = extractor.ExtractToken(expression, index, this.context);
                    if (token != null)
                    {
                        break;
                    }
                }

                if (token == null && !char.IsWhiteSpace(expression[index]))
                {
                    if (unknownStart < 0)
                    {
                        unknownStart = index;
                    }

                    index++;
                    continue;
                }

                if (unknownStart >= 0)
                {
                    tokens.Add(new Token(expression.Substring(unknownStart, index - unknownStart), unknownStart));
                    unknownStart = -1;
                }

                if (token != null)
                {
                    tokens.Add(token);
                }

                index += token?.Length ?? 1;
            }

            if (unknownStart >= 0)
            {
                tokens.Add(new Token(expression.Substring(unknownStart), unknownStart));
            }

            return tokens;
        }

        #endregion
    }
}
