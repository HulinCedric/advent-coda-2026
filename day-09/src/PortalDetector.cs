namespace Day09;

public static class PortalDetector
{
    private const int CriticalThreshold = 10;
    private const int SharpDropThreshold = 6;

    public static string StateOf(int[] sequence)
    {
        if (IsConstant(sequence))
            return AllValuesAtOrBelowZero(sequence) ? "DORMANT" : "STABLE";

        if (IsRising(sequence))
            return DeltaOf(sequence) <= CriticalThreshold ? "RÉVEIL" : "OUVERTURE";

        if (IsSharpDrop(sequence))
            return "DANGER";

        return "STABLE";
    }

    private static bool IsConstant(int[] sequence)
        => sequence.Distinct().Count() == 1;

    private static bool AllValuesAtOrBelowZero(int[] sequence)
        => sequence.All(temperature => temperature <= 0);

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