using System.Text;

namespace Day01;

public sealed class EncodedMessage
{
    private readonly byte[] _bytes;

    private EncodedMessage(byte[] bytes) => _bytes = bytes;

    public static EncodedMessage Parse(string input) => new([.. input.Split(' ').Select(ToByte)]);

    public DecodedMessage Decode() => new(Encoding.UTF8.GetString(_bytes));

    private static byte ToByte(string binaryByte) => Convert.ToByte(binaryByte, 2);
}