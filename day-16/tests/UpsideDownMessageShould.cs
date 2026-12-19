using FluentAssertions;

namespace Day16.Tests;

public class UpsideDownMessage
{
    private const string WordSeparator = "//";
    private const string LetterSeparator = "/";
    private static readonly string LineSeparator = Environment.NewLine;

    public static string DecodedMessage(string encodedMessage)
    {
        var decoded = Words(Lines(encodedMessage))
            .Select<string[], IEnumerable<string>>(words
                => words.Select<string, string>(word => DecodedWord(Letters(word))));

        return string.Join('\n', decoded.Select(line => string.Join(' ', line)));
    }

    private static string DecodedWord(string[] letters) => string.Join("", letters.Select(DecodeLetter));
    private static string[] Lines(string encodedMessage) => encodedMessage.Split(LineSeparator);
    private static List<string[]> Words(string[] lines) => [.. lines.Select(line => line.Split(WordSeparator))];
    private static string[] Letters(string word) => word.Split(LetterSeparator);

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

public class UpsideDownMessageShould
{
    private const string EncodedMessage = """
                                          *~/~/~/*~/~~*~/**~/*/~~**//*~**//*~/~/*/*~**/**/*/*~*//~**/*/***//*~**/**~/~/**/~*/***
                                          ~**/*/~/*~*/**~/**/***/*/~~**//*~**/*/***
                                          ~*/*//*~**/*~/**/***/***/*/~~**//*~~*/*/*~*/***/~~~/~*/~*/*//**~*/**~/**/*~*
                                          ***~/*/~*~*/~*/*~
                                          """;

    [Fact]
    public void Decode_message()
        => UpsideDownMessage.DecodedMessage(EncodedMessage)
            .Should()
            .Be(
                """
                ATTAQUEZ L ATELIER DES LUTINS
                DETRUISEZ LES
                NE LAISSEZ PERSONNE FUIR
                VECNA
                """);
}