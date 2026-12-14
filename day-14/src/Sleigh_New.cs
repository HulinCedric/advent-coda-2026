using System.Text.RegularExpressions;

namespace Authentication;

public static partial class Sleigh_New
{
    public static bool IsValidCode(string input)
    {
        // Like the original, the culture-sensitive comparison ignores invisible characters in the prefix
        if (input is null || !input.StartsWith("ELF-", StringComparison.CurrentCulture))
            return false;

        var match = Code().Match(input);
        if (!match.Success)
            return false;

        var digitSum = match.Groups["digits"].Captures
            .SelectMany(block => block.Value)
            .Sum(digit => digit - '0');
        var expectedControlLetter = digitSum % 2 == 0 ? 'X' : 'Z';

        return match.Groups["control"].Value[0] == expectedControlLetter;
    }

    [GeneratedRegex(@"^[^-]*-(?:\p{Lu}{2}(?<digits>\d{2})-){2}\p{Lu}{2}(?<digits>\d{2})(?<control>[XZ])\z")]
    private static partial Regex Code();
}