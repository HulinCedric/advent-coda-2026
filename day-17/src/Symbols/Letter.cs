namespace Detector.Symbols;

internal sealed record Letter(char Character) : Symbol
{
    public const char First = 'A';
    public const char Last = 'Z';

    public override int Energy => Character - First + 1;
}