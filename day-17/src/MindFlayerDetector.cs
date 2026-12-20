namespace Detector;

public class MindFlayerDetector
{
    public bool IsMindFlayerSignal(string? signal)
    {
        if (signal is null)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(signal)) return false;

        if (!signal.StartsWith("UD-"))
        {
            return false;
        }

        string payload = signal.Substring(3);

        if (payload.Length < 6)
        {
            return false;
        }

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