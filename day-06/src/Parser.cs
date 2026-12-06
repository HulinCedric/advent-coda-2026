using LanguageExt;

namespace GQS;

using Map = Dictionary<char, int>;

public static class ParserExtensions
{
    private static readonly Map Symbols = new()
    {
        { '☃', -2 },
        { '❄', -1 },
        { '0', 0 },
        { '*', 1 },
        { '✦', 2 }
    };

    private static Option<int> ParseToDecimal(string input)
    {
        if (input.Any(c => !Symbols.ContainsKey(c)))
            return Option<int>.None;

        return input.Reverse()
            .Select((c, index) => Symbols[c] * (int)Math.Pow(5, index))
            .Sum();
    }

    public static Option<int> ToDecimal(this string input) => ParseToDecimal(input);
}