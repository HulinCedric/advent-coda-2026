using FluentAssertions;
using static LanguageExt.Prelude;

namespace Day10.Tests;

public class TheSurveillanceLogShould
{
    [Fact]
    public void Identify_the_portal_openings_as_the_observations_in_DANGER()
    {
        // Given
        var observations = Seq(
            "2024-12-08T06:42:01Z ZONE-A STABLE",
            "2024-12-08T06:42:02Z ZONE-B ACTIF",
            "2024-12-08T06:42:03Z ZONE-C DANGER");

        // When
        var portalOpenings = SurveillanceLog.PortalOpenings(observations);

        // Then
        portalOpenings.AsEnumerable().Should().Equal("2024-12-08T06:42:03Z ZONE-C DANGER");
    }

    [Fact]
    public void Locate_every_zone_impacted_by_a_portal_opening_even_once()
    {
        // Given
        var observations = Seq(
            "2024-12-08T06:42:01Z ZONE-A STABLE",
            "2024-12-08T06:42:02Z ZONE-B DANGER",
            "2024-12-08T06:42:03Z ZONE-C DANGER");

        // When
        var impactedZones = SurveillanceLog.ImpactedZones(observations);

        // Then
        impactedZones.AsEnumerable()
            .Should()
            .BeEquivalentTo("ZONE-B", "ZONE-C");
    }

    [Fact]
    public void Locate_each_impacted_zone_only_once_however_many_portal_openings_it_had()
    {
        // Given
        var observations = Seq(
            "2024-12-08T06:43:01Z ZONE-D DANGER",
            "2024-12-08T06:43:02Z ZONE-A STABLE",
            "2024-12-08T06:43:03Z ZONE-D DANGER");

        // When
        var impactedZones = SurveillanceLog.ImpactedZones(observations);

        // Then
        impactedZones.AsEnumerable()
            .Should()
            .Equal("ZONE-D");
    }
}