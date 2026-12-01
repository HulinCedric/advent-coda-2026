using System.Text;

namespace Day01;

public sealed record EncodedMessage
{
    private readonly byte[] _bytes;

    private EncodedMessage(byte[] bytes) => _bytes = bytes;

    public static EncodedMessage Parse(string input)
    {
        var bytes = input
            .Split(' ')
            .Select(ToByte)
            .ToArray();

        return new EncodedMessage(bytes);
    }

    public DecodedMessage Decode()
    {
        var content = Encoding.UTF8.GetString(_bytes);

        return new DecodedMessage(content);
    }

    private static byte ToByte(string binaryByte) => Convert.ToByte(binaryByte, 2);
}