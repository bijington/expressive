using System;

namespace Expressive.Tokenisation
{
    internal class ValueTokenExtractor : ITokenExtractor
    {
        private readonly string value;

        public ValueTokenExtractor(string value)
        {
            this.value = value ?? throw new ArgumentNullException(nameof(value));
        }

        public Token ExtractToken(string expression, int currentIndex, Context context)
        {
            int length = this.value.Length;
            int end = currentIndex + length;
            if (end > expression.Length ||
                (end < expression.Length && char.IsLetterOrDigit(expression[end]) && this.value != ",") ||
                string.Compare(expression, currentIndex, this.value, 0, length, context.ParsingStringComparison) != 0)
            {
                return null;
            }

            return new Token(this.value, currentIndex);
        }
    }
}
