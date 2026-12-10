using LanguageExt;

namespace Day10;

public static class SurveillanceLog
{
    public static Seq<string> PortalOpenings(Seq<string> observations)
        => observations.Filter(observation => observation.EndsWith(" DANGER", StringComparison.Ordinal));
}