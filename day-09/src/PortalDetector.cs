namespace Day09;

public static class PortalDetector
{
    public static string StateOf(int[] sequence)
    {
        if (sequence[^1] < sequence[0])
            return sequence[0] > 0 && sequence[^1] <= sequence[0] - 6 ? "DANGER" : "STABLE";

        if (sequence[0] < sequence[1] && sequence[1] < sequence[2])
            return sequence.Max() - sequence.Min() > 10 ? "OUVERTURE" : "RÉVEIL";

        return sequence.Distinct().Count() == 1 && sequence.All(temperature => temperature <= 0) ? "DORMANT" : "STABLE";
    }
}