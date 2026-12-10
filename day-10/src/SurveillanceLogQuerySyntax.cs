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
               where observation.IsInDanger()
               select observation;

        public Zones ImpactedZones()
            => toSeq(from opening in observations.PortalOpenings()
                     group opening by opening.Zone() into openings
                     select openings.Key);

        public int TotalOpenings() => observations.PortalOpenings().Count;

        public OpeningsByZone OpeningsByZone()
            => toMap(from opening in observations.PortalOpenings()
                     group opening by opening.Zone() into openings
                     select (openings.Key, openings.Count()));

        public Observation FirstPortalAppearance()
            => (from opening in observations.PortalOpenings()
                orderby opening.Time()
                select opening).First();

        public Observation LastPortalAppearance()
            => (from opening in observations.PortalOpenings()
                orderby opening.Time() descending
                select opening).First();

        public Zones MostUnstableZones()
            => from openingsByZone in Seq(observations.OpeningsByZone())
               from zone in openingsByZone.ToSeq()
               let mostOpenings = openingsByZone.MostOpenings()
               where zone.Value == mostOpenings
               select zone.Key;
    }

    extension(OpeningsByZone openingsByZone)
    {
        private int MostOpenings() => openingsByZone.Values.AsEnumerable().Max();
    }

    extension(Observation observation)
    {
        private bool IsInDanger() => observation.State() == Danger;

        private DateTimeOffset Time()
            => DateTimeOffset.Parse(observation.Split(' ')[0], CultureInfo.InvariantCulture);

        private Zone Zone() => observation.Split(' ')[1];

        private State State() => observation.Split(' ')[^1];
    }
}