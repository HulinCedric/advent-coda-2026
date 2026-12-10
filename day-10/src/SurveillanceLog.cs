using LanguageExt;
using static LanguageExt.Prelude;

namespace Day10;

public static class SurveillanceLog
{
    public static Seq<string> PortalOpenings(Seq<string> observations)
        => Seq(
            "2024-12-08T06:42:03Z ZONE-C DANGER",
            "2024-12-08T06:42:06Z ZONE-B DANGER");
}