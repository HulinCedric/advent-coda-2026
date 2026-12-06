using LanguageExt;
using static LanguageExt.Prelude;

namespace GQS;

public static class ParserExtensions
{
    private const int Base = 5;

    private static readonly Map<char, int> Symbols = Map(
        ('☃', -2),
        ('❄', -1),
        ('0', 0),
        ('*', 1),
        ('✦', 2));

    private static Option<int> ParseToDecimal(string input)
        => toSeq(input)
            .Traverse(symbol => Symbols.Find(symbol))
            .Map(digits => digits.Rev().Map(PlaceValue).Kind().Sum())
            .As();

    private static int PlaceValue(int digit, int position) => digit * Power(position);

    private static int Power(int position) => (int)Math.Pow(Base, position);

    public static Option<int> ToDecimal(this string input) => ParseToDecimal(input);
}