namespace Day09;

public static class PortalDetector
{
    public static string StateOf(int[] sequence)
        => sequence.All(temperature => temperature <= 0) ? "DORMANT" : "STABLE";
}