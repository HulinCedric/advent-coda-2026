using FluentAssertions;

namespace Day16.Tests;

public static class UpsideDownMessage
{
    private const string WordSeparator = "//";
    private const string LetterSeparator = "/";
    private static readonly string LineSeparator = Environment.NewLine;

    public static string DecodedMessage(string encodedMessage)
        => encodedMessage
            .Lines()
            .Select(DecodedLine)
            .JoinWith("\n");

    private static string DecodedLine(string line)
        => line
            .Words()
            .Select(DecodedWord)
            .JoinWith(" ");

    private static string DecodedWord(string word)
        => word
            .Letters()
            .Select(DecodeLetter)
            .JoinWith("");

    private static string[] Lines(this string encodedMessage) => encodedMessage.Split(LineSeparator);
    private static string[] Words(this string line) => line.Split(WordSeparator);
    private static string[] Letters(this string word) => word.Split(LetterSeparator);
    private static string JoinWith(this IEnumerable<string> parts, string separator) => string.Join(separator, parts);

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