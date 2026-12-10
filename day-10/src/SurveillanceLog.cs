global using Observation = string;
using LanguageExt;
using static LanguageExt.Prelude;

namespace Day10;

public static class SurveillanceLog
{
    private const string Danger = "DANGER";

    public static Seq<Observation> PortalOpenings(Seq<Observation> observations)
        => observations.Filter(IsInDanger);

    public static Seq<string> ImpactedZones(Seq<Observation> observations)
        => PortalOpenings(observations).Map(ZoneOf).Distinct();

    public static int TotalPortalOpenings(Seq<Observation> observations)
        => PortalOpenings(observations).Count;

    public static Map<string, int> OpeningsByZone(Seq<Observation> observations)
        => PortalOpenings(observations)
            .Map(ZoneOf)
            .Fold(Map<string, int>(), (openingsByZone, zone) => openingsByZone.AddOrUpdate(zone, openings => openings + 1, 1));

    private static bool IsInDanger(Observation observation)
        => StateOf(observation) == Danger;

    private static string ZoneOf(Observation observation)
        => observation.Split(' ')[1];

    private static string StateOf(Observation observation)
        => observation.Split(' ')[^1];
}