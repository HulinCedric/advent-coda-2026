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
        var lines = EncodedMessage.Split(Environment.NewLine);

        lines
            .Should()
            .HaveCount(4);
    }


    [Fact]
    public void split_words()
    {
        var lines = EncodedMessage.Split(Environment.NewLine);

        var words = lines.First().Split("//");

        words
            .Should()
            .HaveCount(5);
    }
}