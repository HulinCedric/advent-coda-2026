global using Observation = string;
global using Zone = string;
global using State = string;
using OpeningsByZone = LanguageExt.Map<string, int>;
using Zones = LanguageExt.Seq<string>;
using Observations = LanguageExt.Seq<string>;
using System.Globalization;
using LanguageExt;
using static LanguageExt.Prelude;

namespace Day10;


public static class SurveillanceLog
{
    private const State Danger = "DANGER";

    public static Observations PortalOpenings(Observations observations) => observations.Filter(IsInDanger);

    public static Zones ImpactedZones(Observations observations)
        => PortalOpenings(observations).Map(ZoneOf).Distinct();

    public static Magnitude MeasureTheMagnitude(Observations observations) => new(OpeningsByZone(observations));

    public static Observation FirstPortalAppearance(Observations observations)
        => PortalChronology(observations).First();

    public static Observation LastPortalAppearance(Observations observations)
        => PortalChronology(observations).Last();

    public static Zones MostUnstableZones(Observations observations)
        => MeasureTheMagnitude(observations).MostUnstableZones;

    private static IEnumerable<Observation> PortalChronology(Observations observations)
        => PortalOpenings(observations).OrderBy(TimeOf);

    private static OpeningsByZone OpeningsByZone(Observations observations)
        => PortalOpenings(observations)
            .Map(ZoneOf)
            .Fold(
                Map<Zone, int>(),
                (openingsByZone, zone) => openingsByZone.AddOrUpdate(zone, openings => openings + 1, 1));

    private static bool IsInDanger(Observation observation) => StateOf(observation) == Danger;

    private static DateTimeOffset TimeOf(Observation observation)
        => DateTimeOffset.Parse(observation.Split(' ')[0], CultureInfo.InvariantCulture);

    private static Zone ZoneOf(Observation observation) => observation.Split(' ')[1];

    private static State StateOf(Observation observation) => observation.Split(' ')[^1];
}

/// <summary>
///     The magnitude of the portal openings: how many openings each zone had, and their total.
/// </summary>
public sealed record Magnitude(OpeningsByZone OpeningsByZone)
{
    public int TotalOpenings => OpeningsByZone.Values.AsEnumerable().Sum();

    public Zones MostUnstableZones => OpeningsByZone.Filter(openings => openings == MostOpenings).Keys.ToSeq();

    private int MostOpenings => OpeningsByZone.Values.AsEnumerable().Max();
}