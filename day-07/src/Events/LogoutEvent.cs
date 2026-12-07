namespace Workshop.Events;

public record LogoutEvent(DateTimeOffset Timestamp, string Elf) : IWorkshopEvent
{
    public override string ToString()
        => $"[{Timestamp.FormatTime()}] {Elf} s’est déconnecté";
}