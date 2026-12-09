using System.Globalization;
using LanguageExt;
using static LanguageExt.Prelude;
using Temperatures = System.Collections.Generic.IReadOnlyList<int>;
using SequenceParsers = System.Func<System.Collections.Generic.IReadOnlyList<int>, LanguageExt.Option<Day09.TemperatureSequence>>[];

namespace Day09;

public static class PortalDetector
{
    public static string CountSequencesInEachState(IEnumerable<string> lines)
        => string.Join('\n', lines
            .Select(TemperaturesOf)
            .Select(StateOf)
            .GroupBy(state => state)
            .OrderBy(states => states.Key, StringComparer.Ordinal)
            .Select(states => $"{states.Key}: {states.Count()}"));

    private static string StateOf(Temperatures temperatures)
        => TemperatureSequence.Interpret(temperatures) switch
        {
            DormantSequence => "DORMANT",
            StableSequence => "STABLE",
            AwakeningSequence => "RÉVEIL",
            OpeningSequence => "OUVERTURE",
            DangerSequence => "DANGER",
        };

    private static Temperatures TemperaturesOf(string line)
        =>
        [
            .. line
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(temperature => int.Parse(temperature, CultureInfo.InvariantCulture)),
        ];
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
    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreConstant(temperatures) && AreAtOrBelowZero(temperatures)
            ? new DormantSequence(temperatures)
            : None;

    private static bool AreAtOrBelowZero(Temperatures temperatures)
        => temperatures.All(temperature => temperature <= 0);
}

public sealed record AwakeningSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreRising(temperatures) && DeltaOf(temperatures) <= CriticalThreshold
            ? new AwakeningSequence(temperatures)
            : None;
}

public sealed record OpeningSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreRising(temperatures) && DeltaOf(temperatures) > CriticalThreshold
            ? new OpeningSequence(temperatures)
            : None;
}

public sealed record DangerSequence(Temperatures Temperatures) : TemperatureSequence(Temperatures)
{
    private const int SharpDropThreshold = 6;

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
    public static Option<TemperatureSequence> Parse(Temperatures temperatures)
        => AreConstant(temperatures) && AreAboveZero(temperatures)
            ? new StableSequence(temperatures)
            : None;

    private static bool AreAboveZero(Temperatures temperatures)
        => temperatures.All(temperature => temperature > 0);
}