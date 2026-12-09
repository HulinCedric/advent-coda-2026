using FluentAssertions;
using FluentAssertions.Extensibility;

[assembly: AssertionEngineInitializer(typeof(AdventCoda.Tests.FluentAssertionsLicense), nameof(AdventCoda.Tests.FluentAssertionsLicense.Accept))]

namespace AdventCoda.Tests;

/// <summary>
/// Accepts the Xceed Fluent Assertions Community License, free for non-commercial use,
/// so the license warning is not printed before the first assertion.
/// </summary>
internal static class FluentAssertionsLicense
{
    public static void Accept() => License.Accepted = true;
}