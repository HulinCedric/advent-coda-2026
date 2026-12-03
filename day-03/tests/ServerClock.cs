using System.Globalization;
using System.Text;

namespace Day03.Tests;

internal sealed class ServerClock
{
    private readonly DateTime start;
    private readonly DateTime realStart = DateTime.UtcNow;

    private ServerClock(DateTime start) => this.start = start;

    public static byte[] FakeTimeForEveryProcess => Encoding.UTF8.GetBytes("/usr/lib64/libfaketime.so.1");

    public byte[] FakeTimeSettings
        => Encoding.UTF8.GetBytes(((long)(start - realStart).TotalSeconds).ToString("+0;-0", CultureInfo.InvariantCulture));

    private DateTime Now => start + (DateTime.UtcNow - realStart);

    public static ServerClock StartingAt(DateTime start) => new(start);

    public Task WaitUntil(DateTime moment) => Task.Delay(moment - Now);
}