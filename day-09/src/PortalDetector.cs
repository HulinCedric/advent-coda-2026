using LanguageExt;
using static LanguageExt.Prelude;
using Temperatures = System.Collections.Generic.IReadOnlyList<int>;

namespace Day09;

public static class PortalDetector
{
    public static string StateOf(Temperatures temperatures)
        => TemperatureSequence.From(temperatures).State;
}

public closed record TemperatureSequence(Temperatures Temperatures)
{
    protected const int CriticalThreshold = 10;

    private static readonly Func<Temperatures, Option<TemperatureSequence>>[] Parsers =
    [
        DormantSequence.Parse,
        StableSequence.Parse,
        AwakeningSequence.Parse,
        OpeningSequence.Parse,
        DangerousSequence.Parse,
    ];

    public abstract string State { get; }

    public static TemperatureSequence From(Temperatures temperatures)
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
        => AreConstant(temperatures) && AllValuesAtOrBelowZero(temperatures)
            ? Some<TemperatureSequence>(new DormantSequence(temperatures))
            : None;

    private static bool AllValuesAtOrBelowZero(Temperatures temperatures)
        => temperatures.All(temperature => temperature <= 0);
}

public sealed record AwakeningSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    public override string State => "RÉVEIL";

    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreRising(temperatures) && DeltaOf(temperatures) <= CriticalThreshold
            ? Some<TemperatureSequence>(new AwakeningSequence(temperatures))
            : None;
}

public sealed record OpeningSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    public override string State => "OUVERTURE";

    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreRising(temperatures) && DeltaOf(temperatures) > CriticalThreshold
            ? Some<TemperatureSequence>(new OpeningSequence(temperatures))
            : None;
}

public sealed record DangerousSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    private const int SharpDropThreshold = 6;

    public override string State => "DANGER";

    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => IsSharpDrop(temperatures)
            ? Some<TemperatureSequence>(new DangerousSequence(temperatures))
            : None;

    private static bool IsSharpDrop(Temperatures temperatures)
        => temperatures is [var first, _, var last]
           && first > 0 && last <= first - SharpDropThreshold;
}

public sealed record StableSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    public override string State => "STABLE";

    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreConstant(temperatures) && AllValuesAboveZero(temperatures)
            ? Some<TemperatureSequence>(new StableSequence(temperatures))
            : None;

    private static bool AllValuesAboveZero(Temperatures temperatures)
        => temperatures.All(temperature => temperature > 0);
}