namespace Day01.Tests;

public class DecodeShould
{
    [Fact]
    public async Task Decode_encoded_message()
    {
        var encodedMessage = await File.ReadAllTextAsync("message", TestContext.Current.CancellationToken);

        var decodedMessage = DecodedMessage.Decode(encodedMessage);

        await Verify(decodedMessage);
    }
}