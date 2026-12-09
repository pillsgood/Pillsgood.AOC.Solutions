using System.Text.RegularExpressions;

namespace AOC.CSharp.Core;

public static class StringExtensions
{
    extension(string str)
    {
        public T MatchWith<T>(Regex regex, Func<Match, T> selector)
        {
            var match = regex.Match(str);
            if (!match.Success)
            {
                throw new ArgumentException("Failed to match regex");
            }

            return selector(match);
        }
    }
}