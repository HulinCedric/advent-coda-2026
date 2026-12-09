using LanguageExt;
using static LanguageExt.Prelude;

namespace Day09.Sequences;

public sealed record DormantSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreConstant(temperatures) && AreNotPositive(temperatures)
            ? new DormantSequence(temperatures)
            : None;

    private static bool AreNotPositive(Temperatures temperatures)
        => !temperatures.Any(IsPositive);
}