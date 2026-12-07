namespace Workshop.Events;

public record LoginEvent(DateTime Timestamp, string Elf) : IWorkshopEvent
{
    public override string ToString()
        => $"[{Timestamp.FormatTime()}] {Elf} s’est connecté";
}