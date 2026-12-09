using LanguageExt;
using static LanguageExt.Prelude;

namespace Day09.Sequences;

public sealed record OpeningSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreRising(temperatures) && DeltaOf(temperatures) > CriticalThreshold
            ? new OpeningSequence(temperatures)
            : None;
}