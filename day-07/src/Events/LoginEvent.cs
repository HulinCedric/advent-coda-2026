namespace Workshop.Events;

public record LoginEvent(DateTimeOffset Timestamp, string Elf) : IWorkshopEvent
{
    public override string ToString()
        => $"[{Timestamp.FormatTime()}] {Elf} s’est connecté";
}