namespace Detector.Symbols;

internal sealed record Digit(char Character) : Symbol
{
    public const char First = '0';
    public const char Last = '9';

    public override int Energy => Character - First;
}