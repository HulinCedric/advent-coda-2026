using FluentAssertions;
using static LanguageExt.Prelude;

namespace Day10.Tests;

public class TheSurveillanceLogShould
{
    [Fact]
    public void Identify_the_portal_openings()
    {
        // Given
        var observations = Seq(
            "2024-12-08T06:42:01Z ZONE-A STABLE",
            "2024-12-08T06:42:02Z ZONE-B ACTIF",
            "2024-12-08T06:42:03Z ZONE-C DANGER",
            "2024-12-08T06:42:04Z ZONE-A STABLE",
            "2024-12-08T06:42:05Z ZONE-D ACTIF",
            "2024-12-08T06:42:06Z ZONE-B DANGER");

        // When
        var portalOpenings = SurveillanceLog.PortalOpenings(observations);

        // Then
        portalOpenings.AsEnumerable().Should().Equal(
            "2024-12-08T06:42:03Z ZONE-C DANGER",
            "2024-12-08T06:42:06Z ZONE-B DANGER");
    }
    [Fact]
    public void Identify_the_portal_openings_as_the_observations_in_DANGER()
    {
        // Given
        var observations = Seq(
            "2024-12-08T06:43:01Z ZONE-D DANGER",
            "2024-12-08T06:43:02Z ZONE-A STABLE",
            "2024-12-08T06:43:03Z ZONE-A DANGER");

        // When
        var portalOpenings = SurveillanceLog.PortalOpenings(observations);

        // Then
        portalOpenings.AsEnumerable().Should().Equal(
            "2024-12-08T06:43:01Z ZONE-D DANGER",
            "2024-12-08T06:43:03Z ZONE-A DANGER");
    }
}