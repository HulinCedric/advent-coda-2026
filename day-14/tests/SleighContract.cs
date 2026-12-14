using FluentAssertions;

namespace Authentication.Tests;

/// <summary>Rules every implementation of the sleigh code validation must follow.</summary>
public abstract class SleighContract
{
    protected abstract bool IsValidCode(string code);

    [Theory]
    // Statement examples
    [InlineData("ELF-AB12-CD34-EF56Z", "its digits 1+2+3+4+5+6 = 21 are odd, so the control letter is Z")]
    [InlineData("ELF-ZZ99-AA00-BB11X", "its digits 9+9+0+0+1+1 = 20 are even, so the control letter is X")]
    [InlineData("ELF-AB09-AA10-BB87Z", "its digits 0+9+1+0+8+7 = 25 are odd, so the control letter is Z")]
    // Bounds of the digit sum
    [InlineData("ELF-AA00-AA00-AA00X", "the smallest digit sum, 0, is even, so the control letter is X")]
    [InlineData("ELF-AA01-AA00-AA00Z", "a digit sum of 1 is odd, so the control letter is Z")]
    [InlineData("ELF-ZZ99-ZZ99-ZZ99X", "the largest digit sum, 54, is even, so the control letter is X")]
    // Current behavior kept: any Unicode uppercase letter or decimal digit is accepted,
    // and a non-ASCII digit counts as its character code minus '0'
    [InlineData("ELF-ÉÀ12-CD34-EF56Z", "accented capitals count as uppercase letters, and 1+2+3+4+5+6 = 21 is odd")]
    [InlineData("ELF-ΑΒ12-CD34-EF56Z", "Greek capitals count as uppercase letters, and 1+2+3+4+5+6 = 21 is odd")]
    [InlineData("ELF-AB١٢-CD34-EF56Z", "Arabic-Indic digits count as 1585 and 1586, and 1585+1586+3+4+5+6 = 3189 is odd")]
    [InlineData("ELF-AB１２-CD34-EF56Z", "full-width digits count as 65249 and 65250, and 65249+65250+3+4+5+6 = 130517 is odd")]
    // Current behavior kept: the ELF- prefix is compared with the current culture,
    // which ignores invisible characters such as control characters and zero-width spaces
    [InlineData("\u00ADELF-AB12-CD34-EF56Z", "a soft hyphen before ELF- is ignored")]
    [InlineData("E\u200BLF-AB12-CD34-EF56Z", "a zero-width space inside ELF- is ignored")]
    [InlineData("ELF\u0000-AB12-CD34-EF56Z", "a null character inside ELF- is ignored")]
    public void Accept_a_code_that_follows_every_rule(string code, string reason) =>
        IsValidCode(code).Should().BeTrue(reason);

    [Theory]
    // Statement examples
    [InlineData("ELF-AB1-CD34-EF56X", "its first block has a single digit (wrong format)")]
    [InlineData("ELF-ab12-CD34-EF56X", "its first block has lowercase letters")]
    [InlineData("ELF-AB12-CD34-EF56Y", "Y is not a control letter")]
    [InlineData("ELF-AB12-CD34", "it misses a block")]
    // Control letter against the digit sum
    [InlineData("ELF-AB12-CD34-EF56X", "its digits 1+2+3+4+5+6 = 21 are odd, so the control letter must be Z")]
    [InlineData("ELF-ZZ99-AA00-BB11Z", "its digits 9+9+0+0+1+1 = 20 are even, so the control letter must be X")]
    [InlineData("ELF-AB12-CD34-EF56z", "the control letter must be an uppercase X or Z")]
    [InlineData("ELF-AB12-CD34-EF56", "its last block has no control letter")]
    [InlineData("ELF-AB12-CD34-EF56ZZ", "its last block has two control letters")]
    [InlineData("ELF-AB12Z-CD34-EF56Z", "only the last block ends with a control letter")]
    // Missing code
    [InlineData(null, "there is no code")]
    [InlineData("", "the code is empty")]
    [InlineData("   ", "the code is only whitespace")]
    // ELF- prefix
    [InlineData("AB12-CD34-EF56Z", "it does not start with ELF-")]
    [InlineData("elf-AB12-CD34-EF56Z", "its prefix must be ELF- in uppercase")]
    [InlineData("ELV-AB12-CD34-EF56Z", "its prefix must be exactly ELF-")]
    [InlineData(" ELF-AB12-CD34-EF56Z", "nothing may come before ELF-")]
    // Exactly 3 blocks separated by -
    [InlineData("ELF-AB12-CD34-EF56-GH78Z", "it has 4 blocks instead of 3")]
    [InlineData("ELF-AB12CD34-EF56Z", "its first two blocks are not separated by -")]
    [InlineData("ELF-AB12_CD34-EF56Z", "its blocks must be separated by -")]
    [InlineData("ELF--AB12-CD34-EF56Z", "it has an empty block after ELF-")]
    [InlineData("ELF-AB12-CD34-EF56Z-", "it ends with a separator")]
    [InlineData("ELF-AB12-CD34-EF56Z ", "nothing may come after the control letter")]
    // 2 uppercase letters followed by 2 digits in each block
    [InlineData("ELF-A12-CD34-EF56Z", "its first block has a single letter")]
    [InlineData("ELF-ABC12-CD34-EF56Z", "its first block has three letters")]
    [InlineData("ELF-1B12-CD34-EF56Z", "its first block starts with a digit instead of a letter")]
    [InlineData("ELF-AB1C-CD34-EF56Z", "its first block ends with a letter instead of a digit")]
    [InlineData("ELF-12AB-CD34-EF56Z", "its first block has the digits before the letters")]
    [InlineData("ELF-AB12-cd34-EF56Z", "its second block has lowercase letters")]
    [InlineData("ELF-AB12-CD3-EF56Z", "its second block has a single digit")]
    [InlineData("ELF-AB12-CD34-ef56Z", "its last block has lowercase letters")]
    [InlineData("ELF-AB12-CD34-EF5Z", "its last block has a single digit")]
    [InlineData("ELF-A!12-CD34-EF56Z", "a block holds only letters and digits")]
    [InlineData("ELF-AB 2-CD34-EF56Z", "a block may not contain a space")]
    // Codes found in the elves' sample
    [InlineData("ELF-eE2UYEavID", "it has a single block of random characters")]
    [InlineData("ELF-zerp-efqt-fvng", "its blocks are lowercase letters without digits or control letter")]
    public void Reject_a_code_that_breaks_a_rule(string? code, string reason) =>
        IsValidCode(code!).Should().BeFalse(reason);
}