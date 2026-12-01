using System.Text;

namespace Day01;

public class DecodedMessage
{
    public static string Decode(string encodedMessage)
    {
        var bytes = encodedMessage
            .Split(' ')
            .Select(binary => Convert.ToByte(binary, 2))
            .ToArray();

        return Encoding.UTF8.GetString(bytes);
    }
}