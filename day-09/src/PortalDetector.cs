using LanguageExt;
using static LanguageExt.Prelude;

namespace Day09;

public static class PortalDetector
{
    public static string StateOf(int[] temperatures)
        => TemperatureSequence.From(temperatures).State;
}

public closed record TemperatureSequence(IReadOnlyList<int> Temperatures)
{
    protected const int CriticalThreshold = 10;

    private static readonly Func<int[], Option<TemperatureSequence>>[] Parsers =
    [
        DormantSequence.Parse,
        StableSequence.Parse,
        AwakeningSequence.Parse,
        OpeningSequence.Parse,
        DangerousSequence.Parse,
    ];

    public abstract string State { get; }

    public static TemperatureSequence From(int[] temperatures)
        => toSeq(Parsers)
            .Choose(parse => parse(temperatures))
            .Head
            .IfNone(new StableSequence(temperatures));

    protected static bool AreConstant(int[] temperatures)
        => temperatures.Distinct().Count() == 1;

    protected static bool AreRising(int[] temperatures)
        => temperatures[0] < temperatures[1] && temperatures[1] < temperatures[2];

    protected static int DeltaOf(int[] temperatures)
        => temperatures.Max() - temperatures.Min();
}

public sealed record DormantSequence(IReadOnlyList<int> Temperatures) : TemperatureSequence(Temperatures)
{
    public override string State => "DORMANT";

    public static Option<TemperatureSequence> Parse(int[] temperatures)
        => AreConstant(temperatures) && AllValuesAtOrBelowZero(temperatures)
            ? Some<TemperatureSequence>(new DormantSequence(temperatures))
            : None;

    private static bool AllValuesAtOrBelowZero(int[] temperatures)
        => temperatures.All(temperature => temperature <= 0);
}

public sealed record AwakeningSequence(IReadOnlyList<int> Temperatures) : TemperatureSequence(Temperatures)
{
    public override string State => "RÉVEIL";

    public static Option<TemperatureSequence> Parse(int[] temperatures)
        => AreRising(temperatures) && DeltaOf(temperatures) <= CriticalThreshold
            ? Some<TemperatureSequence>(new AwakeningSequence(temperatures))
            : None;
}

public sealed record OpeningSequence(IReadOnlyList<int> Temperatures) : TemperatureSequence(Temperatures)
{
    public override string State => "OUVERTURE";

    public static Option<TemperatureSequence> Parse(int[] temperatures)
        => AreRising(temperatures) && DeltaOf(temperatures) > CriticalThreshold
            ? Some<TemperatureSequence>(new OpeningSequence(temperatures))
            : None;
}

public sealed record DangerousSequence(IReadOnlyList<int> Temperatures) : TemperatureSequence(Temperatures)
{
    private const int SharpDropThreshold = 6;

    public override string State => "DANGER";

    public static Option<TemperatureSequence> Parse(int[] temperatures)
        => IsSharpDrop(temperatures)
            ? Some<TemperatureSequence>(new DangerousSequence(temperatures))
            : None;

    private static bool IsSharpDrop(int[] temperatures)
    {
        var first = temperatures[0];
        var last = temperatures[^1];

        return first > 0 && last <= first - SharpDropThreshold;
    }
}

public sealed record StableSequence(IReadOnlyList<int> Temperatures) : TemperatureSequence(Temperatures)
{
    public override string State => "STABLE";

    public static Option<TemperatureSequence> Parse(int[] temperatures)
        => AreConstant(temperatures) && AllValuesAboveZero(temperatures)
            ? Some<TemperatureSequence>(new StableSequence(temperatures))
            : None;

    private static bool AllValuesAboveZero(int[] temperatures)
        => temperatures.All(temperature => temperature > 0);
}