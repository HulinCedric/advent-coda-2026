namespace Detector.Symbols;

internal sealed record Noise : Symbol
{
    public override int Energy => 0;
}