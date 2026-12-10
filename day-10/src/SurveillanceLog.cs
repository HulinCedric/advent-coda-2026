global using Observation = string;
global using Zone = string;
global using State = string;
using System.Globalization;
using LanguageExt;
using OpeningsByZone = LanguageExt.Map<string, int>;
using Zones = LanguageExt.Seq<string>;
using Observations = LanguageExt.Seq<string>;

namespace Day10;

public static class SurveillanceLog
{
    private const State Danger = "DANGER";

    public static Observations PortalOpenings(Observations observations) => observations.Filter(IsInDanger);

    public static Zones ImpactedZones(Observations observations)
        => PortalOpenings(observations)
            .Map(ZoneOf)
            .Distinct();

    public static int TotalOpenings(Observations observations) => PortalOpenings(observations).Count;

    public static OpeningsByZone OpeningsByZone(Observations observations)
        => PortalOpenings(observations)
            .GroupBy(ZoneOf)
            .Select(openings => (openings.Key, openings.Count()))
            .ToMap();

    public static Observation FirstPortalAppearance(Observations observations)
        => PortalChronology(observations).First();

    public static Observation LastPortalAppearance(Observations observations) => PortalChronology(observations).Last();

    public static Zones MostUnstableZones(Observations observations)
        => MostOpened(OpeningsByZone(observations));

    private static IEnumerable<Observation> PortalChronology(Observations observations)
        => PortalOpenings(observations).OrderBy(TimeOf);

    private static Zones MostOpened(OpeningsByZone openingsByZone)
        => openingsByZone.Filter(openings => openings == MostOpenings(openingsByZone)).Keys.ToSeq();

    private static int MostOpenings(OpeningsByZone openingsByZone) => openingsByZone.Values.AsEnumerable().Max();

    private static bool IsInDanger(Observation observation) => StateOf(observation) == Danger;

    private static DateTimeOffset TimeOf(Observation observation)
        => DateTimeOffset.Parse(observation.Split(' ')[0], CultureInfo.InvariantCulture);

    private static Zone ZoneOf(Observation observation) => observation.Split(' ')[1];

    private static State StateOf(Observation observation) => observation.Split(' ')[^1];
}