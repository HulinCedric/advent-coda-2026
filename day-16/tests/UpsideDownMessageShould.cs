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
        var lines = Lines();

        lines
            .Should()
            .HaveCount(4);
    }

    private static string[] Lines() => EncodedMessage.Split(Environment.NewLine);


    [Fact]
    public void split_words()
    {
        var lines = Lines();

        var words = Words(lines).First();

        words
            .Should()
            .HaveCount(5);
    }

    private static List<string[]> Words(string[] lines) => [.. lines.Select(line => line.Split("//"))];
}