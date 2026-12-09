using LanguageExt;
using static LanguageExt.Prelude;

namespace Day09.Sequences;

public sealed record DormantSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreConstant(temperatures) && AreNegative(temperatures)
            ? new DormantSequence(temperatures)
            : None;

    private static bool AreNegative(Temperatures temperatures)
        => temperatures.All(IsNegative);
}