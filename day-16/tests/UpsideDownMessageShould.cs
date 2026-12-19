using FluentAssertions;

namespace Day16.Tests;

public class UpsideDownMessageShould
{
    private const string EncodedMessage = """
                                          *~/~/~/*~/~~*~/**~/*/~~**//*~**//*~/~/*/*~**/**/*/*~*//~**/*/***//*~**/**~/~/**/~*/***
                                          ~**/*/~/*~*/**~/**/***/*/~~**//*~**/*/***
                                          ~*/*//*~**/*~/**/***/***/*/~~**//*~~*/*/*~*/***/~~~/~*/~*/*//**~*/**~/**/*~*
                                          ***~/*/~*~*/~*/*~
                                          """;

    [Fact]
    public void split_lines()
    {
        var lines = Lines(EncodedMessage);

        lines
            .Should()
            .HaveCount(4);
    }

    [Fact]
    public void split_words()
    {
        var lines = Lines(EncodedMessage);

        var words = Words(lines).First();

        words
            .Should()
            .HaveCount(5);
    }

    [Theory]
    [InlineData("*~", "A")]
    [InlineData("~***", "B")]
    public void decode_letter(string encodedLetter, string expectedLetter)
    {
        var decodedLetter = DecodeLetter(encodedLetter);

        decodedLetter
            .Should()
            .Be(expectedLetter);
    }

    private static string DecodeLetter(string encodedLetter)
        => encodedLetter switch
        {
            "*~" => "A",
            "~***" => "B",

            _ => encodedLetter
        };

    private static string[] Lines(string encodedMessage) => encodedMessage.Split(Environment.NewLine);

    private static List<string[]> Words(string[] lines) => [.. lines.Select(line => line.Split("//"))];
}