namespace Day01.Tests;

public class EncodedMessageShould
{
    [Fact]
    public async Task Be_decoded()
    {
        var encodedMessage = EncodedMessage.Parse(await FileContent());

        var decodedMessage = encodedMessage.Decode();

        await Verify(decodedMessage.Content);
    }

    private static async Task<string> FileContent()
        => await File.ReadAllTextAsync("message", TestContext.Current.CancellationToken);
}