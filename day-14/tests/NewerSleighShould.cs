namespace Authentication.Tests;

public class NewerSleighShould : SleighContract
{
    protected override bool IsValidCode(string code) => Sleigh_Newer.IsValidCode(code);
}