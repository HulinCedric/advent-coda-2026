using Detector.Symbols;

namespace Detector.Readings;

internal sealed record Reading(int Energy, bool HeardLetter, bool HeardDigit, ReadingStatus Status)
{
    private const int OverloadThreshold = 100;
    private const int DigitOnlyThreshold = 21;

    public static Reading Silence => new(Energy: 0, HeardLetter: false, HeardDigit: false, ReadingStatus.Listening);

    public bool RevealsMindFlayer
        => Status switch
        {
            ReadingStatus.Listening => HeardEnoughToReveal,
            ReadingStatus.Overloaded => true,
            _ => false
        };

    private bool HeardEnoughToReveal
        => (HeardLetter, HeardDigit) switch
        {
            (true, true) => int.IsEvenInteger(Energy),
            (false, true) => Energy > DigitOnlyThreshold,
            _ => false
        };

    public Reading Receive(Symbol symbol)
        => Status is not ReadingStatus.Listening
            ? this
            : symbol is Noise
                ? this with { Status = ReadingStatus.Corrupted }
                : Settle(Absorb(symbol));

    private Reading Absorb(Symbol symbol)
        => this with
        {
            Energy = Energy + symbol.Energy,
            HeardLetter = HeardLetter || symbol is Letter,
            HeardDigit = HeardDigit || symbol is Digit
        };

    private static Reading Settle(Reading reading)
        => reading.Energy switch
        {
            > OverloadThreshold => reading with { Status = ReadingStatus.Overloaded },
            < 0 => reading with { Status = ReadingStatus.Drained },
            _ => reading
        };
}