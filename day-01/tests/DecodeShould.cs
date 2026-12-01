namespace Day01.Tests;

public class DecodeShould
{
    [Fact]
    public async Task Decode_encoded_message()
    {
        var encodedMessage = EncodedMessage.Parse(await FileContent());

        var decodedMessage = encodedMessage.Decode();

        await Verify(decodedMessage.Content);
    }

    private static async Task<string> FileContent()
        => await File.ReadAllTextAsync("message", TestContext.Current.CancellationToken);
}