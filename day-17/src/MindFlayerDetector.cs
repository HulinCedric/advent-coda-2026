using LanguageExt;
using static LanguageExt.Prelude;

namespace Detector;

public class MindFlayerDetector
{
    private const string UpsideDownPrefix = "UD-";
    private const int MinimumPayloadLength = 6;

    public bool IsMindFlayerSignal(string? signal)
        => Payload(signal)
            .Map(Listen)
            .Exists(reading => reading.RevealsMindFlayer);

    private static Option<string> Payload(string? signal)
        => Optional(signal)
            .Filter(candidate => candidate.StartsWith(UpsideDownPrefix, StringComparison.Ordinal))
            .Map(candidate => candidate[UpsideDownPrefix.Length..])
            .Filter(payload => payload.Length >= MinimumPayloadLength);

    private static Reading Listen(string payload)
        => payload.Aggregate(Reading.Silence, (reading, symbol) => reading.Receive(symbol));
}

internal enum ReadingStatus
{
    Listening,
    Overloaded,
    Drained,
    Corrupted
}

internal sealed record Reading(int Energy, bool HeardLetter, bool HeardDigit, ReadingStatus Status)
{
    private const int BoostEnergy = 10;
    private const int DrainEnergy = -5;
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

    public Reading Receive(char symbol)
        => Status is not ReadingStatus.Listening
            ? this
            : symbol switch
            {
                >= 'A' and <= 'Z' => Absorb(symbol - 'A' + 1, letter: true),
                >= '0' and <= '9' => Absorb(symbol - '0', digit: true),
                '#' => Absorb(BoostEnergy),
                '!' => Absorb(DrainEnergy),
                _ => this with { Status = ReadingStatus.Corrupted }
            };

    private Reading Absorb(int energy, bool letter = false, bool digit = false)
        => Settle(this with
        {
            Energy = Energy + energy,
            HeardLetter = HeardLetter || letter,
            HeardDigit = HeardDigit || digit
        });

    private static Reading Settle(Reading reading)
        => reading.Energy switch
        {
            > OverloadThreshold => reading with { Status = ReadingStatus.Overloaded },
            < 0 => reading with { Status = ReadingStatus.Drained },
            _ => reading
        };
}