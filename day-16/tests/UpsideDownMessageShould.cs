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
    [InlineData("~*~*", "C")]
    [InlineData("~**", "D")]
    [InlineData("*", "E")]
    [InlineData("**~*", "F")]
    [InlineData("~~*", "G")]
    [InlineData("****", "H")]
    [InlineData("**", "I")]
    [InlineData("*~~~", "J")]
    [InlineData("~*~", "K")]
    [InlineData("*~**", "L")]
    [InlineData("~~", "M")]
    [InlineData("~*", "N")]
    [InlineData("~~~", "O")]
    [InlineData("*~~*", "P")]
    [InlineData("~~*~", "Q")]
    [InlineData("*~*", "R")]
    [InlineData("***", "S")]
    [InlineData("~", "T")]
    [InlineData("**~", "U")]
    [InlineData("***~", "V")]
    [InlineData("*~~", "W")]
    [InlineData("~**~", "X")]
    [InlineData("~*~~", "Y")]
    [InlineData("~~**", "Z")]
    public void decode_letter(string encodedLetter, string expectedLetter)
    {
        var decodedLetter = DecodeLetter(encodedLetter);

        decodedLetter
            .Should()
            .Be(expectedLetter);
    }

    [Fact]
    public void decode_word()
    {
        var lines = Lines(EncodedMessage);

        var words = Words(lines).First();

        var word = words.First();

        var letters = Letters(word);

        var decodedWord = DecodedWord(letters);

        decodedWord
            .Should()
            .Be("ATTAQUEZ");
    }

    [Fact]
    public void decode_message()
        => DecodedMessage(EncodedMessage)
            .Should()
            .Be(
                """
                ATTAQUEZ L ATELIER DES LUTINS
                DETRUISEZ LES
                NE LAISSEZ PERSONNE FUIR
                VECNA
                """);

    private static string DecodedMessage(string encodedMessage)
    {
        var decoded = Words(Lines(encodedMessage))
            .Select(words => words.Select(word => DecodedWord(Letters(word))));

        var decodedMessage = string.Join('\n', decoded.Select(line => string.Join(' ', line)));
        return decodedMessage;
    }

    private static string DecodedWord(string[] letters) => string.Join("", letters.Select(DecodeLetter));

    private static string[] Lines(string encodedMessage) => encodedMessage.Split('\n');

    private static List<string[]> Words(string[] lines) => [.. lines.Select(line => line.Split("//"))];
    private static string[] Letters(string word) => word.Split("/");

    private static string DecodeLetter(string encodedLetter)
        => encodedLetter switch
        {
            "*~" => "A",
            "~***" => "B",
            "~*~*" => "C",
            "~**" => "D",
            "*" => "E",
            "**~*" => "F",
            "~~*" => "G",
            "****" => "H",
            "**" => "I",
            "*~~~" => "J",
            "~*~" => "K",
            "*~**" => "L",
            "~~" => "M",
            "~*" => "N",
            "~~~" => "O",
            "*~~*" => "P",
            "~~*~" => "Q",
            "*~*" => "R",
            "***" => "S",
            "~" => "T",
            "**~" => "U",
            "***~" => "V",
            "*~~" => "W",
            "~**~" => "X",
            "~*~~" => "Y",
            "~~**" => "Z",
            _ => encodedLetter
        };
}