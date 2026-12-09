using LanguageExt;
using static LanguageExt.Prelude;

namespace Day09.Sequences;

public sealed record AwakeningSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreRising(temperatures) && DeltaOf(temperatures) <= CriticalThreshold
            ? new AwakeningSequence(temperatures)
            : None;
}