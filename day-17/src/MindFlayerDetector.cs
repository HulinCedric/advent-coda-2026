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
        => payload
            .Select(Pulse.Of)
            .Aggregate(Reading.Silence, (reading, pulse) => reading.Receive(pulse));
}

internal enum PulseKind
{
    Letter,
    Digit,
    Boost,
    Drain,
    Noise
}

internal readonly record struct Pulse(PulseKind Kind, int Energy)
{
    private const int BoostEnergy = 10;
    private const int DrainEnergy = -5;

    public static Pulse Of(char symbol)
        => symbol switch
        {
            >= 'A' and <= 'Z' => new Pulse(PulseKind.Letter, symbol - 'A' + 1),
            >= '0' and <= '9' => new Pulse(PulseKind.Digit, symbol - '0'),
            '#' => new Pulse(PulseKind.Boost, BoostEnergy),
            '!' => new Pulse(PulseKind.Drain, DrainEnergy),
            _ => new Pulse(PulseKind.Noise, 0)
        };
}

internal abstract record Reading
{
    public static Reading Silence { get; } = new Listening(Energy: 0, HeardLetter: false, HeardDigit: false);
    public static Reading Overloaded { get; } = new Settled(Verdict: true);
    public static Reading Drained { get; } = new Settled(Verdict: false);
    public static Reading Corrupted { get; } = new Settled(Verdict: false);

    public abstract bool RevealsMindFlayer { get; }

    public abstract Reading Receive(Pulse pulse);
}

internal sealed record Listening(int Energy, bool HeardLetter, bool HeardDigit) : Reading
{
    private const int OverloadThreshold = 100;
    private const int DigitOnlyThreshold = 21;

    public override bool RevealsMindFlayer
        => (HeardLetter, HeardDigit) switch
        {
            (true, true) => int.IsEvenInteger(Energy),
            (false, true) => Energy > DigitOnlyThreshold,
            _ => false
        };

    public override Reading Receive(Pulse pulse)
        => pulse.Kind == PulseKind.Noise
            ? Corrupted
            : Settle(Absorb(pulse));

    private Listening Absorb(Pulse pulse)
        => new(
            Energy + pulse.Energy,
            HeardLetter || pulse.Kind == PulseKind.Letter,
            HeardDigit || pulse.Kind == PulseKind.Digit);

    private static Reading Settle(Listening reading)
        => reading.Energy switch
        {
            > OverloadThreshold => Overloaded,
            < 0 => Drained,
            _ => reading
        };
}

internal sealed record Settled(bool Verdict) : Reading
{
    public override bool RevealsMindFlayer => Verdict;

    public override Reading Receive(Pulse pulse) => this;
}