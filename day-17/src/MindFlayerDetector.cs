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
            .Select(Symbol.Recognize)
            .Aggregate(Reading.Silence, (reading, symbol) => reading.Receive(symbol));
}

internal closed record Symbol
{
    public abstract int Energy { get; }

    public static Symbol Recognize(char character)
        => character switch
        {
            >= Letter.First and <= Letter.Last => new Letter(character),
            >= Digit.First and <= Digit.Last => new Digit(character),
            Boost.Character => new Boost(),
            Drain.Character => new Drain(),
            _ => new Noise()
        };
}

internal sealed record Letter(char Character) : Symbol
{
    public const char First = 'A';
    public const char Last = 'Z';

    public override int Energy => Character - First + 1;
}

internal sealed record Digit(char Character) : Symbol
{
    public const char First = '0';
    public const char Last = '9';

    public override int Energy => Character - First;
}

internal sealed record Boost : Symbol
{
    public const char Character = '#';

    public override int Energy => 10;
}

internal sealed record Drain : Symbol
{
    public const char Character = '!';

    public override int Energy => -5;
}

internal sealed record Noise : Symbol
{
    public override int Energy => 0;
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