namespace Day09;

public static class PortalDetector
{
    public static string StateOf(int[] temperatures)
        => TemperatureSequence.From(temperatures).State;
}

public abstract class TemperatureSequence
{
    protected const int CriticalThreshold = 10;

    public abstract string State { get; }

    public static TemperatureSequence From(int[] temperatures)
        => DormantSequence.TryFrom(temperatures)
           ?? AwakeningSequence.TryFrom(temperatures)
           ?? OpeningSequence.TryFrom(temperatures)
           ?? DangerousSequence.TryFrom(temperatures)
           ?? (TemperatureSequence)new StableSequence();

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

public sealed class DangerousSequence : TemperatureSequence
{
    private const int SharpDropThreshold = 6;

    public override string State => "DANGER";

    public static DangerousSequence? TryFrom(int[] temperatures)
        => IsSharpDrop(temperatures) ? new DangerousSequence() : null;

    private static bool IsSharpDrop(int[] temperatures)
    {
        var first = temperatures[0];
        var last = temperatures[^1];

        return first > 0 && last <= first - SharpDropThreshold;
    }
}

public sealed class StableSequence : TemperatureSequence
{
    public override string State => "STABLE";
}