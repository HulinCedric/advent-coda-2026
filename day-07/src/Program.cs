namespace Workshop;

class Program
{
    private const string Tiko = "Tiko";
    private const string Luma = "Luma";
    private const string Brum = "Brum";

    public static void Main(string[] args)
    {
        var workshop = new Workshop(TimeProvider.System);

        workshop.Login(Luma);

        // Simule le temps de réparation éclair des lutins
        Thread.Sleep(1000);
        workshop.Repair(Brum, "traîneau");

        workshop.Login(Tiko);
        Thread.Sleep(1000);
        workshop.Assemble(Tiko, 1, "train");
        workshop.Logout(Tiko);

        workshop.Events
            .ToList()
            .ForEach(Console.WriteLine);
    }
}