using Detector.Readings;
using Detector.Symbols;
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