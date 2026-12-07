namespace Workshop.Events;

public record RepairEvent(
    DateTime Timestamp,
    string Elf,
    string Object
) : IWorkshopEvent
{
    public override string ToString()
        => $"[{Timestamp.FormatTime()}] {Elf} a réparé 1 {Object}";
}