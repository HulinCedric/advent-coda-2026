using LanguageExt;
using NFluent;
using static LanguageExt.Prelude;

namespace GQS.Tests;

public class GqsParserShould
{
    [Theory]
    [InlineData("☃", -2)]
    [InlineData("❄", -1)]
    [InlineData("0", 0)]
    [InlineData("*", 1)]
    [InlineData("✦", 2)]
    [InlineData("✦*0❄", 274)]
    [InlineData("✦**", 56)]
    [InlineData("✦00*0❄✦", 31372)]
    [InlineData("*00000000000000000000000", 11920928955078125)]
    public void Parse_GQS_Returns_Its_Decimal_Representation(string gqs, decimal expectedValue)
        => Check.That(gqs.ToDecimal())
            .IsEqualTo(Some(expectedValue));

    [Theory]
    [InlineData("🎄")]
    [InlineData("☃❄0*✦🎄")]
    public void Fail_to_parse_Invalid_GQS(string invalidGqs)
        => Check.That(invalidGqs.ToDecimal())
            .IsEqualTo(Option<decimal>.None);
}