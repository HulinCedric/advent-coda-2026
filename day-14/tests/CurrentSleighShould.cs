namespace Authentication.Tests;

public class CurrentSleighShould : SleighContract
{
    protected override bool IsValidCode(string code) => Sleigh.IsValidCode(code);
}