using LanguageExt;
using static LanguageExt.Prelude;

namespace Day09.Sequences;

public sealed record DangerSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    private const int SharpDropThreshold = 6;

    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => DropSharply(temperatures)
            ? new DangerSequence(temperatures)
            : None;

    private static bool DropSharply(Temperatures temperatures)
        => temperatures is [var first, _, var last]
           && IsPositive(first) && last <= first - SharpDropThreshold;

    private static bool IsPositive(int temperature)
        => temperature > 0;
}