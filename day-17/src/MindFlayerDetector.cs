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

        for (int i = 0; i < payload.Length; i++)
        {
            char c = payload[i];

            if (char.IsAsciiLetterUpper(c))
            {
                hasAlpha = true;
                energy += (c - 'A' + 1);
            }
            else if (char.IsAsciiDigit(c))
            {
                hasDigit = true;
                energy += (c - '0');
            }
            else if (c == '#')
            {
                energy += 10;
            }
            else if (c == '!')
            {
                energy -= 5;
            }
            else
            {
                return false;
            }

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