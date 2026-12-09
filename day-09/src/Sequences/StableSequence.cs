using LanguageExt;
using static LanguageExt.Prelude;

namespace Day09.Sequences;

public sealed record StableSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreConstant(temperatures) && AreAboveZero(temperatures)
            ? new StableSequence(temperatures)
            : None;

    private static bool AreAboveZero(Temperatures temperatures)
        => temperatures.All(temperature => temperature > 0);
}