using System.Text;

namespace Expressive
{
    internal static class VariableName
    {
        // The scanner already found the matching unescaped closing bracket.
        internal static string Decode(string token)
        {
            int end = token.Length - 1;
            int slash = token.IndexOf('\\');
            if (slash < 0)
            {
                return token.Substring(1, end - 1);
            }

            var name = new StringBuilder(end - 1);
            name.Append(token, 1, slash - 1);
            for (int i = slash; i < end; i++)
            {
                if (token[i] == '\\' && i + 1 < end &&
                    (token[i + 1] == '[' || token[i + 1] == ']' || token[i + 1] == '\\'))
                {
                    i++;
                }
                name.Append(token[i]);
            }
            return name.ToString();
        }
    }
}
