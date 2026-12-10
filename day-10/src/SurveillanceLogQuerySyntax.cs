using System.Globalization;
using LanguageExt;
using static LanguageExt.Prelude;
using OpeningsByZone = LanguageExt.Map<string, int>;
using Zones = LanguageExt.Seq<string>;
using Observations = LanguageExt.Seq<string>;

namespace Day10.QuerySyntax;

public static class SurveillanceLog
{
    private const State Danger = "DANGER";

    extension(Observations observations)
    {
        public Observations PortalOpenings()
            => from observation in observations
               where IsInDanger(observation)
               select observation;

        public Zones ImpactedZones()
            => toSeq(from opening in observations.PortalOpenings()
                     group opening by ZoneOf(opening) into openings
                     select openings.Key);

        public int TotalOpenings() => observations.PortalOpenings().Count;

        public OpeningsByZone OpeningsByZone()
            => toMap(from opening in observations.PortalOpenings()
                     group opening by ZoneOf(opening) into openings
                     select (openings.Key, openings.Count()));

        public Observation FirstPortalAppearance()
            => (from opening in observations.PortalOpenings()
                orderby TimeOf(opening)
                select opening).First();

        public Observation LastPortalAppearance()
            => (from opening in observations.PortalOpenings()
                orderby TimeOf(opening) descending
                select opening).First();

        public Zones MostUnstableZones()
            => from openingsByZone in Seq(observations.OpeningsByZone())
               from zone in openingsByZone.ToSeq()
               where zone.Value == openingsByZone.MostOpenings()
               select zone.Key;
    }

    extension(OpeningsByZone openingsByZone)
    {
        private int MostOpenings() => openingsByZone.Values.AsEnumerable().Max();
    }

    private static bool IsInDanger(Observation observation) => StateOf(observation) == Danger;

    private static DateTimeOffset TimeOf(Observation observation)
        => DateTimeOffset.Parse(observation.Split(' ')[0], CultureInfo.InvariantCulture);

    private static Zone ZoneOf(Observation observation) => observation.Split(' ')[1];

    private static State StateOf(Observation observation) => observation.Split(' ')[^1];
}