using FluentAssertions;

namespace Day01.Tests;

public class DecodeShould
{
    [Theory]
    [InlineData("01000011", 'C')]
    [InlineData("01101000", 'h')]
    public void Convert_binary_to_character(string binary, char expectedCharacter)
    {
        var character = ToCharacter(binary);

        character.Should().Be(expectedCharacter);
    }

    private static char ToCharacter(string binary) => (char)Convert.ToInt32(binary, 2);

    [Fact]
    public void Parse_binary_sequence()
    {
        var encodedMessage = "01000011 01101000";

        var decodedMessage = Parse(encodedMessage);

        decodedMessage.Should().Be("Ch");
    }

    private static string Parse(string binarySequence)
    {
        var characters = binarySequence.Split(' ')
            .Select(binary => ToCharacter(binary))
            .ToArray();
        return new string(characters);
    }
}