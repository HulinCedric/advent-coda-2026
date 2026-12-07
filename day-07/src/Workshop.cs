using Workshop.Events;

namespace Workshop;

public class Workshop(TimeProvider timeProvider)
{
    private readonly List<IWorkshopEvent> _events = [];

    public void Login(string elf)
        => _events.Add(new LoginEvent(Now(), elf));

    public void Logout(string elf)
        => _events.Add(new LogoutEvent(Now(), elf));

    public void Assemble(string elf, int quantity, string toy)
        => _events.Add(new AssemblyEvent(Now(), elf, quantity, toy));

    public void PackageToys(string elf, int quantity, string toy)
        => _events.Add(new PackagingEvent(Now(), elf, quantity, toy));

    public void Repair(string elf, string obj)
        => _events.Add(new RepairEvent(Now(), elf, obj));

    public IReadOnlyList<IWorkshopEvent> Events => _events.AsReadOnly();

    private DateTime Now() => timeProvider.GetLocalNow().DateTime;
}