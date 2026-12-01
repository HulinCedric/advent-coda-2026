using System.Text;

namespace Day01;

public sealed record EncodedMessage
{
    private readonly string[] _binaryBytes;

    private EncodedMessage(string[] binaryBytes) => _binaryBytes = binaryBytes;

    public static EncodedMessage Parse(string input) => new(input.Split(' '));

    public DecodedMessage Decode()
    {
        var bytes = _binaryBytes
            .Select(ToByte)
            .ToArray();

        var content = Encoding.UTF8.GetString(bytes);

        return new DecodedMessage(content);
    }

    private static byte ToByte(string binaryByte) => Convert.ToByte(binaryByte, 2);
}