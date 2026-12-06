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

    private static int ParseToDecimalUnsafe(string input)
        => input.Reverse()
            .Select((c, index) => Symbols[c] * (int)Math.Pow(5, index))
            .Sum();

    public static int ToDecimalUnsafe(this string input) => ParseToDecimalUnsafe(input);

    public static Option<int> ToDecimal(this string input)
    {
        try
        {
            return ParseToDecimalUnsafe(input);
        }
        catch
        {
            return Option<int>.None;
        }
    }
}