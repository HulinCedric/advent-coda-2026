namespace Day04;

public static class SleighBells
{
    public static IEnumerable<string> Ring(int bells)
        => Enumerable.Range(1, bells).Select(_ => "DING");
}