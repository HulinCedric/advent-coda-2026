namespace Detector;

internal sealed record Drain : Symbol
{
    public const char Character = '!';

    public override int Energy => -5;
}