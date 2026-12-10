global using Observation = string;
using System.Globalization;
using LanguageExt;
using static LanguageExt.Prelude;

namespace Day10;

public static class SurveillanceLog
{
    private const string Danger = "DANGER";

    public static Seq<Observation> PortalOpenings(Seq<Observation> observations) => observations.Filter(IsInDanger);

    public static Seq<string> ImpactedZones(Seq<Observation> observations)
        => PortalOpenings(observations).Map(ZoneOf).Distinct();

    public static Magnitude MeasureTheMagnitude(Seq<Observation> observations) => new(OpeningsByZone(observations));

    public static Observation FirstPortalAppearance(Seq<Observation> observations)
        => PortalChronology(observations).First();

    public static Observation LastPortalAppearance(Seq<Observation> observations)
        => PortalChronology(observations).Last();

    public static Seq<string> MostUnstableZones(Seq<Observation> observations)
        => MeasureTheMagnitude(observations).MostUnstableZones;

    private static IEnumerable<Observation> PortalChronology(Seq<Observation> observations)
        => PortalOpenings(observations).OrderBy(TimeOf);

    private static Map<string, int> OpeningsByZone(Seq<Observation> observations)
        => PortalOpenings(observations)
            .Map(ZoneOf)
            .Fold(
                Map<string, int>(),
                (openingsByZone, zone) => openingsByZone.AddOrUpdate(zone, openings => openings + 1, 1));

    private static bool IsInDanger(Observation observation) => StateOf(observation) == Danger;

    private static DateTimeOffset TimeOf(Observation observation)
        => DateTimeOffset.Parse(observation.Split(' ')[0], CultureInfo.InvariantCulture);

    private static string ZoneOf(Observation observation) => observation.Split(' ')[1];

    private static string StateOf(Observation observation) => observation.Split(' ')[^1];
}

/// <summary>
///     The magnitude of the portal openings: how many openings each zone had, and their total.
/// </summary>
public sealed record Magnitude(Map<string, int> OpeningsByZone)
{
    public int TotalOpenings => Enumerable.Sum(OpeningsByZone.Values);

    public Seq<string> MostUnstableZones => toSeq(OpeningsByZone.Filter(openings => openings == MostOpenings).Keys);

    private int MostOpenings => Enumerable.Max(OpeningsByZone.Values);
}