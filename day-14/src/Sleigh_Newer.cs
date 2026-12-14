namespace Authentication;

public static class Sleigh_Newer
{
    private const string Prefix = "ELF-";
    private const int CodeLength = 19;
    private const int BlockLength = 4;
    private const char Separator = '-';

    private static ReadOnlySpan<int> BlockStarts => [4, 9, 14];
    private static ReadOnlySpan<int> SeparatorPositions => [8, 13];

    public static bool IsValidCode(string input)
    {
        if (input is null)
            return false;
        
        if (input.Length != CodeLength)
            return false;

        var code = input.AsSpan();
        if (!code.StartsWith(Prefix, StringComparison.Ordinal))
            return false;

        foreach (var position in SeparatorPositions)
        {
            if (code[position] != Separator)
                return false;
        }

        var digitSum = 0;
        foreach (var start in BlockStarts)
        {
            var block = code.Slice(start, BlockLength);
            if (!char.IsAsciiLetterUpper(block[0]))
                return false;
            
            if (!char.IsAsciiLetterUpper(block[1]))
                return false;
            
            if (!char.IsAsciiDigit(block[2]))
                return false;
            
            if (!char.IsAsciiDigit(block[3]))
                return false;

            digitSum += block[2] - '0' + (block[3] - '0');
        }

        var expectedControlLetter = digitSum % 2 == 0 ? 'X' : 'Z';
        return code[^1] == expectedControlLetter;
    }
}