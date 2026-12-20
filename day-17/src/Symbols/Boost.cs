namespace Detector.Symbols;

internal sealed record Boost : Symbol
{
    public const char Character = '#';

    public override int Energy => 10;
}