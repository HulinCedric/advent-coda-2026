namespace Day04;

public static class SleighBells
{
    public static IEnumerable<string> Ring(int bells) => Enumerable.Range(1, bells).Select(SoundOf);

    private static string SoundOf(int bell) => Ding(bell) + Dong(bell) + Clang(bell);

    private static string Ding(int bell) => "DING";
    private static string Dong(int bell) => IsEven(bell) ? "-DONG" : "";
    private static string Clang(int bell) => IsMultipleOf4(bell) ? "-CLANG" : "";

    private static bool IsEven(int bell) => bell % 2 == 0;
    private static bool IsMultipleOf4(int bell) => bell % 4 == 0;
}