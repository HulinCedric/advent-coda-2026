using FluentAssertions;
using LanguageExt;
using static LanguageExt.Prelude;

namespace Day16.Tests;

public static class UpsideDownMessage
{
    private const string EncodedWordSeparator = "//";
    private const string DecodedWordSeparator = " ";
    private const string EncodedLetterSeparator = "/";
    private const string DecodedLetterSeparator = "";
    private static readonly string EncodedLineSeparator = Environment.NewLine;
    private static readonly string DecodedLineSeparator = Environment.NewLine;

    private static readonly Map<string, string> Alphabet = Map(
        ("*~", "A"),
        ("~***", "B"),
        ("~*~*", "C"),
        ("~**", "D"),
        ("*", "E"),
        ("**~*", "F"),
        ("~~*", "G"),
        ("****", "H"),
        ("**", "I"),
        ("*~~~", "J"),
        ("~*~", "K"),
        ("*~**", "L"),
        ("~~", "M"),
        ("~*", "N"),
        ("~~~", "O"),
        ("*~~*", "P"),
        ("~~*~", "Q"),
        ("*~*", "R"),
        ("***", "S"),
        ("~", "T"),
        ("**~", "U"),
        ("***~", "V"),
        ("*~~", "W"),
        ("~**~", "X"),
        ("~*~~", "Y"),
        ("~~**", "Z"));

    public static string DecodedMessage(string encodedMessage)
        => encodedMessage
            .Lines()
            .Select(DecodedLine)
            .JoinWith(DecodedLineSeparator);

    private static string DecodedLine(string line)
        => line
            .Words()
            .Select(DecodedWord)
            .JoinWith(DecodedWordSeparator);

    private static string DecodedWord(string word)
        => word
            .Letters()
            .Select(DecodedLetter)
            .JoinWith(DecodedLetterSeparator);

    extension(string encodedMessage)
    {
        private string[] Lines() => encodedMessage.Split(EncodedLineSeparator);
        private string[] Words() => encodedMessage.Split(EncodedWordSeparator);
        private string[] Letters() => encodedMessage.Split(EncodedLetterSeparator);
    }

    private static string JoinWith(this IEnumerable<string> parts, string separator) => string.Join(separator, parts);

    private static string DecodedLetter(string encodedLetter)
        => Alphabet
            .Find(encodedLetter)
            .IfNone(encodedLetter);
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