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

    extension(Observations observations)
    {
        public Observations PortalOpenings() => observations.Filter(IsInDanger);

        public Zones ImpactedZones()
            => observations.PortalOpenings()
                .Map(ZoneOf)
                .Distinct();

        public int TotalOpenings() => observations.PortalOpenings().Count;

        public OpeningsByZone OpeningsByZone()
            => observations.PortalOpenings()
                .GroupBy(ZoneOf)
                .Select(openings => (openings.Key, openings.Count()))
                .ToMap();

        public Observation FirstPortalAppearance() => observations.PortalChronology().First();

        public Observation LastPortalAppearance() => observations.PortalChronology().Last();

        public Zones MostUnstableZones() => observations.OpeningsByZone().MostOpened();

        private Observations PortalChronology()
            => observations.PortalOpenings()
                .OrderBy(TimeOf)
                .AsIterable()
                .ToSeq();
    }

    extension(OpeningsByZone openingsByZone)
    {
        private Zones MostOpened()
            => openingsByZone.Filter(openings => openings == openingsByZone.MostOpenings()).Keys.ToSeq();

        private int MostOpenings() => openingsByZone.Values.AsEnumerable().Max();
    }

    private static bool IsInDanger(Observation observation) => StateOf(observation) == Danger;

    private static DateTimeOffset TimeOf(Observation observation)
        => DateTimeOffset.Parse(observation.Split(' ')[0], CultureInfo.InvariantCulture);

    private static Zone ZoneOf(Observation observation) => observation.Split(' ')[1];

    private static State StateOf(Observation observation) => observation.Split(' ')[^1];
}