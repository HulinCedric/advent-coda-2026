using System.Text;

namespace Day01;

public sealed record EncodedMessage
{
    private readonly string[] _binaryCharacters;

    private EncodedMessage(string[] binaryCharacters) => _binaryCharacters = binaryCharacters;

    public static EncodedMessage Parse(string input) => new(input.Split(' '));

    public DecodedMessage Decode()
    {
        var bytes = _binaryCharacters
            .Select(ToByte)
            .ToArray();

        var content = Encoding.UTF8.GetString(bytes);

        return new DecodedMessage(content);
    }

    private static byte ToByte(string binaryCharacter) => Convert.ToByte(binaryCharacter, 2);
}