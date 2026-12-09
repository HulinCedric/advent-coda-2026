namespace Day09;

public static class PortalDetector
{
    private const int CriticalThreshold = 10;
    private const int SharpDropThreshold = 6;

    public static string StateOf(int[] sequence)
    {
        if (DormantSequence.TryFrom(sequence) is { } dormant)
            return dormant.State;

        if (IsRising(sequence))
            return DeltaOf(sequence) <= CriticalThreshold ? "RÉVEIL" : "OUVERTURE";

        if (IsSharpDrop(sequence))
            return "DANGER";

        return "STABLE";
    }

    private static bool IsRising(int[] sequence)
        => sequence[0] < sequence[1] && sequence[1] < sequence[2];

    private static int DeltaOf(int[] sequence)
        => sequence.Max() - sequence.Min();

    private static bool IsSharpDrop(int[] sequence)
    {
        var first = sequence[0];
        var last = sequence[^1];

        return first > 0 && last <= first - SharpDropThreshold;
    }
}

public abstract class TemperatureSequence
{
    public abstract string State { get; }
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