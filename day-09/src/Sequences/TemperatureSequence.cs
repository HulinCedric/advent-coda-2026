using LanguageExt;
using static LanguageExt.Prelude;
using SequenceParsers = System.Func<System.Collections.Generic.IReadOnlyList<int>, LanguageExt.Option<Day09.Sequences.TemperatureSequence>>[];

namespace Day09.Sequences;

public closed record TemperatureSequence(Temperatures Temperatures)
{
    protected const int CriticalThreshold = 10;

    private static readonly SequenceParsers Parsers =
    [
        DormantSequence.Parse,
        StableSequence.Parse,
        AwakeningSequence.Parse,
        OpeningSequence.Parse,
        DangerSequence.Parse,
    ];

    public static TemperatureSequence Interpret(Temperatures temperatures)
        => toSeq(Parsers)
            .Choose(parse => parse(temperatures))
            .Head
            .IfNone(new StableSequence(temperatures));

    protected static bool AreConstant(Temperatures temperatures)
        => temperatures.Distinct().Count() == 1;

    protected static bool AreRising(Temperatures temperatures)
        => temperatures is [var first, var second, var third]
           && first < second && second < third;

    protected static int DeltaOf(Temperatures temperatures)
        => temperatures.Max() - temperatures.Min();

    protected static bool IsPositive(int temperature)
        => temperature > 0;

    protected static bool IsNegative(int temperature)
        => !IsPositive(temperature);
}