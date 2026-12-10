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
        portalOpenings.AsEnumerable()
            .Should()
            .Equal("2024-12-08T06:42:03Z ZONE-C DANGER");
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

    [Fact]
    public void Count_the_total_number_of_portal_openings()
    {
        // Given
        var observations = Seq(
            "2024-12-08T06:42:01Z ZONE-A DANGER",
            "2024-12-08T06:42:02Z ZONE-B STABLE",
            "2024-12-08T06:42:03Z ZONE-A DANGER");

        // When
        var magnitude = SurveillanceLog.MeasureTheMagnitude(observations);

        // Then
        magnitude.TotalOpenings.Should().Be(2);
    }

    [Fact]
    public void Break_down_the_portal_openings_by_zone()
    {
        // Given
        var observations = Seq(
            "2024-12-08T06:42:01Z ZONE-A DANGER",
            "2024-12-08T06:42:02Z ZONE-B DANGER",
            "2024-12-08T06:42:03Z ZONE-C STABLE",
            "2024-12-08T06:42:04Z ZONE-A DANGER");

        // When
        var magnitude = SurveillanceLog.MeasureTheMagnitude(observations);

        // Then
        magnitude.OpeningsByZone.AsEnumerable()
            .Should()
            .BeEquivalentTo([("ZONE-A", 2), ("ZONE-B", 1)]);
    }

    [Fact]
    public void Identify_the_first_appearance_of_a_portal_despite_the_temporal_distortions()
    {
        // Given
        var observations = Seq(
            "2024-12-08T06:42:03Z ZONE-C DANGER",
            "2024-12-08T06:42:00Z ZONE-B STABLE",
            "2024-12-08T06:42:01Z ZONE-A DANGER");

        // When
        var firstAppearance = SurveillanceLog.FirstPortalAppearance(observations);

        // Then
        firstAppearance.Should().Be("2024-12-08T06:42:01Z ZONE-A DANGER");
    }

    [Fact]
    public void Identify_the_last_appearance_of_a_portal_despite_the_temporal_distortions()
    {
        // Given
        var observations = Seq(
            "2024-12-08T06:42:03Z ZONE-C DANGER",
            "2024-12-08T06:42:04Z ZONE-B STABLE",
            "2024-12-08T06:42:01Z ZONE-A DANGER");

        // When
        var lastAppearance = SurveillanceLog.LastPortalAppearance(observations);

        // Then
        lastAppearance.Should().Be("2024-12-08T06:42:03Z ZONE-C DANGER");
    }

    [Fact]
    public void Identify_the_most_unstable_zones_as_those_with_the_most_portal_openings()
    {
        // Given
        var observations = Seq(
            "2024-12-08T06:42:01Z ZONE-A DANGER",
            "2024-12-08T06:42:02Z ZONE-B DANGER",
            "2024-12-08T06:42:03Z ZONE-C DANGER",
            "2024-12-08T06:42:04Z ZONE-A DANGER",
            "2024-12-08T06:42:05Z ZONE-C DANGER");

        // When
        var mostUnstableZones = SurveillanceLog.MostUnstableZones(observations);

        // Then
        mostUnstableZones.AsEnumerable()
            .Should()
            .BeEquivalentTo("ZONE-A", "ZONE-C");
    }

    [Fact]
    public Task Answer_every_mission_on_the_surveillance_log()
    {
        // Given
        var observations = toSeq(File.ReadAllLines("surveillance.log"));

        // When
        var magnitude = SurveillanceLog.MeasureTheMagnitude(observations);
        var answers = new
        {
            PortalOpenings = SurveillanceLog.PortalOpenings(observations),
            ImpactedZones = SurveillanceLog.ImpactedZones(observations),
            magnitude.TotalOpenings,
            OpeningsByZone = magnitude.OpeningsByZone.ToDictionary(opening => opening.Key, opening => opening.Value),
            FirstPortalAppearance = SurveillanceLog.FirstPortalAppearance(observations),
            LastPortalAppearance = SurveillanceLog.LastPortalAppearance(observations),
            magnitude.MostUnstableZones,
        };

        // Then
        return Verify(answers);
    }
}