using System.Numerics;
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

    private static Option<decimal> ParseToDecimal(string input)
        => toSeq(input)
            .Traverse(symbol => Symbols.Find(symbol))
            .Map(digits => digits.Rev().Map(PlaceValue).Kind().Sum())
            .As();

    private static decimal PlaceValue(int digit, int position) => digit * Power(position);

    private static decimal Power(int position) => (decimal)BigInteger.Pow(Base, position);

    public static Option<decimal> ToDecimal(this string input) => ParseToDecimal(input);
}