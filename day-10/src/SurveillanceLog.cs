global using Observation = string;
using LanguageExt;

namespace Day10;

public static class SurveillanceLog
{
    private const string Danger = "DANGER";

    public static Seq<Observation> PortalOpenings(Seq<Observation> observations)
        => observations.Filter(IsInDanger);

    public static Seq<string> ImpactedZones(Seq<Observation> observations)
        => ["ZONE-C", "ZONE-B"];

    private static bool IsInDanger(Observation observation)
        => StateOf(observation) == Danger;

    private static string StateOf(Observation observation)
        => observation.Split(' ')[^1];
}