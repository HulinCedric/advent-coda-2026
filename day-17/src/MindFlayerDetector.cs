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

internal sealed record Reading(int Energy, bool HeardLetter, bool HeardDigit, bool? Verdict = null)
{
    private const int BoostEnergy = 10;
    private const int DrainEnergy = -5;
    private const int OverloadThreshold = 100;
    private const int DigitOnlyThreshold = 21;

    public static Reading Silence => new(Energy: 0, HeardLetter: false, HeardDigit: false);

    public bool RevealsMindFlayer
        => Verdict ?? (HeardLetter, HeardDigit) switch
        {
            (true, true) => int.IsEvenInteger(Energy),
            (false, true) => Energy > DigitOnlyThreshold,
            _ => false
        };

    public Reading Receive(char symbol)
        => Verdict is not null
            ? this
            : symbol switch
            {
                >= 'A' and <= 'Z' => Absorb(symbol - 'A' + 1, letter: true),
                >= '0' and <= '9' => Absorb(symbol - '0', digit: true),
                '#' => Absorb(BoostEnergy),
                '!' => Absorb(DrainEnergy),
                _ => Decided(false)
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
            > OverloadThreshold => reading.Decided(true),
            < 0 => reading.Decided(false),
            _ => reading
        };

    private Reading Decided(bool verdict) => this with { Verdict = verdict };
}