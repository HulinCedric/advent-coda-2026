namespace Authentication.Tests;

public class NewSleighShould : SleighContract
{
    protected override bool IsValidCode(string code) => Sleigh_Regex.IsValidCode(code);
}