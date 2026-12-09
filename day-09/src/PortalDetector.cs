namespace Day09;

public static class PortalDetector
{
    public static string StateOf(int[] sequence)
    {
        if (sequence.Distinct().Count() > 1)
            return "RÉVEIL";

        return sequence.All(temperature => temperature <= 0) ? "DORMANT" : "STABLE";
    }
}