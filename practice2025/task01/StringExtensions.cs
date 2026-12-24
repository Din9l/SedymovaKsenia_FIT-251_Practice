using System;
using System.Linq;

namespace task01;

public static class StringExtensions
{
    public static bool IsPalindrome(this string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return false;
        }

        var cleanedChars = input
            .Where(c => !char.IsWhiteSpace(c) && !char.IsPunctuation(c))
            .Select(char.ToLowerInvariant)
            .ToArray();

        if (cleanedChars.Length == 0)
        {
            return false;
        }

        return cleanedChars.SequenceEqual(cleanedChars.Reverse());
    }
}
