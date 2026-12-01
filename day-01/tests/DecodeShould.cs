using FluentAssertions;

namespace Day01.Tests;

public class DecodeShould
{
    [Fact]
    public void Convert_binary_to_character()
    {
        var binary = "01000011";

        var character = (char)Convert.ToInt32(binary, 2);

        character.Should().Be('C');
    }
}