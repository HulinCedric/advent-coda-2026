namespace Workshop.Events;

public record RepairEvent(
    DateTimeOffset Timestamp,
    string Elf,
    string Object
) : IWorkshopEvent
{
    public override string ToString()
        => $"[{Timestamp.FormatTime()}] {Elf} a réparé 1 {Object}";
}