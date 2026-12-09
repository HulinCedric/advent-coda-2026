namespace Day09;

public static class PortalDetector
{
    private const int SharpDropThreshold = 6;

    public static string StateOf(int[] sequence)
    {
        if (DormantSequence.TryFrom(sequence) is { } dormant)
            return dormant.State;

        if (AwakeningSequence.TryFrom(sequence) is { } awakening)
            return awakening.State;

        if (OpeningSequence.TryFrom(sequence) is { } opening)
            return opening.State;

        if (IsSharpDrop(sequence))
            return "DANGER";

        return "STABLE";
    }

    private static bool IsSharpDrop(int[] sequence)
    {
        var first = sequence[0];
        var last = sequence[^1];

        return first > 0 && last <= first - SharpDropThreshold;
    }
}

public abstract class TemperatureSequence
{
    protected const int CriticalThreshold = 10;

    public abstract string State { get; }

    protected static bool IsRising(int[] temperatures)
        => temperatures[0] < temperatures[1] && temperatures[1] < temperatures[2];

    protected static int DeltaOf(int[] temperatures)
        => temperatures.Max() - temperatures.Min();
}

public sealed class DormantSequence : TemperatureSequence
{
    public override string State => "DORMANT";

    public static DormantSequence? TryFrom(int[] temperatures)
        => IsConstant(temperatures) && AllValuesAtOrBelowZero(temperatures) ? new DormantSequence() : null;

    private static bool IsConstant(int[] temperatures)
        => temperatures.Distinct().Count() == 1;

    private static bool AllValuesAtOrBelowZero(int[] temperatures)
        => temperatures.All(temperature => temperature <= 0);
}

public sealed class AwakeningSequence : TemperatureSequence
{
    public override string State => "RÉVEIL";

    public static AwakeningSequence? TryFrom(int[] temperatures)
        => IsRising(temperatures) && DeltaOf(temperatures) <= CriticalThreshold ? new AwakeningSequence() : null;
}

public sealed class OpeningSequence : TemperatureSequence
{
    public override string State => "OUVERTURE";

    public static OpeningSequence? TryFrom(int[] temperatures)
        => IsRising(temperatures) && DeltaOf(temperatures) > CriticalThreshold ? new OpeningSequence() : null;
}