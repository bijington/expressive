using System.Globalization;

namespace Expressive.Tokenisation
{
    internal class NumericTokenExtractor : ITokenExtractor
    {
        public Token ExtractToken(string expression, int currentIndex, Context context)
        {
            var character = expression[currentIndex];

            if (!IsValidStart(character, context, NumberStyles.Any))
            {
                return null;
            }

            var end = GetNumberEnd(expression, currentIndex, context, NumberStyles.Any);

            return new Token(expression.Substring(currentIndex, end - currentIndex), currentIndex);
        }

        private static int GetNumberEnd(string expression, int startIndex, Context context, NumberStyles numberStyles)
        {
            // The caller has already validated the initial digit, sign or separator.
            int index = startIndex + 1;
            while (index < expression.Length)
            {
                char character = expression[index];
                if (char.IsDigit(character))
                {
                    index++;
                    continue;
                }

                if ((numberStyles & NumberStyles.AllowExponent) != 0 &&
                    (character == 'e' || character == 'E') &&
                    char.IsDigit(expression[index - 1]) &&
                    index + 1 < expression.Length &&
                    IsValidStart(expression[index + 1], context, NumberStyles.Integer))
                {
                    return GetNumberEnd(expression, index + 1, context, NumberStyles.Integer);
                }

                if ((numberStyles & NumberStyles.AllowDecimalPoint) == 0 || character != context.DecimalSeparator)
                {
                    break;
                }

                numberStyles &= ~NumberStyles.AllowDecimalPoint;
                index++;
            }

            return index;
        }

        private static bool IsSignCharacter(char character) => character == '-' || character == '\u2212' || character == '+';

        private static bool IsValidStart(char character, Context context, NumberStyles numberStyles) =>
            char.IsDigit(character) ||
            (numberStyles & NumberStyles.AllowLeadingSign) != 0 && IsSignCharacter(character) ||
            (numberStyles & NumberStyles.AllowDecimalPoint) != 0 && character == context.DecimalSeparator;
    }
}
