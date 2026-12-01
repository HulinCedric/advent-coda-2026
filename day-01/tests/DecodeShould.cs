using FluentAssertions;

namespace Day01.Tests;

public class DecodeShould
{
    [Theory]
    [InlineData("01000011", 'C')]
    [InlineData("01101000", 'h')]
    public void Convert_binary_to_character(string binary, char expectedCharacter)
    {
        var character = DecodedMessage.Decode(binary);

        character.Should().Be(expectedCharacter.ToString());
    }

    [Fact]
    public void Parse_binary_sequence()
    {
        var encodedMessage =
            "01000011 01101000 01100101 01110010 11000010 10110111 01100101 00100000 01100001 01101101 01101001 11000010 10110111 01100101";

        var decodedMessage = DecodedMessage.Decode(encodedMessage);

        decodedMessage.Should().Be("Cher·e ami·e");
    }

    [Fact]
    public async Task Decode_encoded_message()
    {
        var encodedMessage = await File.ReadAllTextAsync("message", TestContext.Current.CancellationToken);

        var decodedMessage = DecodedMessage.Decode(encodedMessage);

        await Verify(decodedMessage);
    }
}