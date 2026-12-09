using LanguageExt;
using static LanguageExt.Prelude;
using Temperatures = System.Collections.Generic.IReadOnlyList<int>;
using SequenceParsers = System.Func<System.Collections.Generic.IReadOnlyList<int>, LanguageExt.Option<Day09.TemperatureSequence>>[];

namespace Day09;

public static class PortalDetector
{
    public static string StateOf(Temperatures temperatures)
        => TemperatureSequence.Interpret(temperatures).State;
}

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

    public abstract string State { get; }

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
}

public sealed record DormantSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    public override string State => "DORMANT";

    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreConstant(temperatures) && AreAtOrBelowZero(temperatures)
            ? new DormantSequence(temperatures)
            : None;

    private static bool AreAtOrBelowZero(Temperatures temperatures)
        => temperatures.All(temperature => temperature <= 0);
}

public sealed record AwakeningSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    public override string State => "RÉVEIL";

    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreRising(temperatures) && DeltaOf(temperatures) <= CriticalThreshold
            ? new AwakeningSequence(temperatures)
            : None;
}

public sealed record OpeningSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    public override string State => "OUVERTURE";

    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreRising(temperatures) && DeltaOf(temperatures) > CriticalThreshold
            ? new OpeningSequence(temperatures)
            : None;
}

public sealed record DangerSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    private const int SharpDropThreshold = 6;

    public override string State => "DANGER";

    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => DropSharply(temperatures)
            ? new DangerSequence(temperatures)
            : None;

    private static bool DropSharply(Temperatures temperatures)
        => temperatures is [var first, _, var last]
           && first > 0 && last <= first - SharpDropThreshold;
}

public sealed record StableSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    public override string State => "STABLE";

    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreConstant(temperatures) && AreAboveZero(temperatures)
            ? new StableSequence(temperatures)
            : None;

    private static bool AreAboveZero(Temperatures temperatures)
        => temperatures.All(temperature => temperature > 0);
}