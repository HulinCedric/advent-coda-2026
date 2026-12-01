using FluentAssertions;

namespace Day01.Tests;

public class DecodeShould
{
    [Theory]
    [InlineData("01000011", 'C')]
    [InlineData("01101000", 'h')]
    public void Convert_binary_to_character(string binary, char expectedCharacter)
    {
        var character = (char)Convert.ToInt32(binary, 2);

        character.Should().Be(expectedCharacter);
    }
}