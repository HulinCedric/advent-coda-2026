using LanguageExt;
using static LanguageExt.Prelude;

namespace Detector;

public class MindFlayerDetector
{
    private const string UpsideDownPrefix = "UD-";
    private const int MinimumPayloadLength = 6;

    public bool IsMindFlayerSignal(string? signal)
        => Payload(signal).Exists(IsMindFlayerPayload);

    private static Option<string> Payload(string? signal)
        => Optional(signal)
            .Filter(candidate => candidate.StartsWith(UpsideDownPrefix, StringComparison.Ordinal))
            .Map(candidate => candidate[UpsideDownPrefix.Length..])
            .Filter(payload => payload.Length >= MinimumPayloadLength);

    private static bool IsMindFlayerPayload(string payload)
    {
        int energy = 0;
        bool hasAlpha = false;
        bool hasDigit = false;

        foreach (var pulse in payload.Select(Pulse.Of))
        {
            if (pulse.Kind == PulseKind.Noise)
            {
                return false;
            }

            energy += pulse.Energy;
            hasAlpha |= pulse.Kind == PulseKind.Letter;
            hasDigit |= pulse.Kind == PulseKind.Digit;

            if (energy > 100)
            {
                return true;
            }

            if (energy < 0)
            {
                return false;
            }
        }

        if (hasAlpha && hasDigit)
        {
            return energy % 2 == 0;
        }

        if (hasDigit)
        {
            return energy > 21;
        }

        return false;
    }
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