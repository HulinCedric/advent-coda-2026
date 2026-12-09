namespace Day09;

public static class PortalDetector
{
    public static string StateOf(int[] temperatures)
        => TemperatureSequence.Parse(temperatures).State;
}

public closed record TemperatureSequence
{
    protected const int CriticalThreshold = 10;

    private static readonly TemperatureSequence[] Sequences =
    [
        new DormantSequence(),
        new StableSequence(),
        new AwakeningSequence(),
        new OpeningSequence(),
        new DangerousSequence(),
    ];

    public abstract string State { get; }

    public static TemperatureSequence Parse(int[] temperatures)
        => Sequences.FirstOrDefault(sequence => sequence.Describes(temperatures)) ?? new StableSequence();

    protected abstract bool Describes(int[] temperatures);

    protected static bool IsConstant(int[] temperatures)
        => temperatures.Distinct().Count() == 1;

    protected static bool IsRising(int[] temperatures)
        => temperatures[0] < temperatures[1] && temperatures[1] < temperatures[2];

    protected static int DeltaOf(int[] temperatures)
        => temperatures.Max() - temperatures.Min();
}

public sealed record DormantSequence : TemperatureSequence
{
    public override string State => "DORMANT";

    protected override bool Describes(int[] temperatures)
        => IsConstant(temperatures) && AllValuesAtOrBelowZero(temperatures);

    private static bool AllValuesAtOrBelowZero(int[] temperatures)
        => temperatures.All(temperature => temperature <= 0);
}

public sealed record AwakeningSequence : TemperatureSequence
{
    public override string State => "RÉVEIL";

    protected override bool Describes(int[] temperatures)
        => IsRising(temperatures) && DeltaOf(temperatures) <= CriticalThreshold;
}

public sealed record OpeningSequence : TemperatureSequence
{
    public override string State => "OUVERTURE";

    protected override bool Describes(int[] temperatures)
        => IsRising(temperatures) && DeltaOf(temperatures) > CriticalThreshold;
}

public sealed record DangerousSequence : TemperatureSequence
{
    private const int SharpDropThreshold = 6;

    public override string State => "DANGER";

    protected override bool Describes(int[] temperatures)
        => IsSharpDrop(temperatures);

    private static bool IsSharpDrop(int[] temperatures)
    {
        var first = temperatures[0];
        var last = temperatures[^1];

        return first > 0 && last <= first - SharpDropThreshold;
    }
}

public sealed record StableSequence : TemperatureSequence
{
    public override string State => "STABLE";

    protected override bool Describes(int[] temperatures)
        => IsConstant(temperatures) && AllValuesAboveZero(temperatures);

    private static bool AllValuesAboveZero(int[] temperatures)
        => temperatures.All(temperature => temperature > 0);
}