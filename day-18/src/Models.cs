namespace Sleigh;

public class Sleigh(IEnumerable<KeyValuePair<Child, string>> loads) : Dictionary<Child, string>(loads);
public record Gift(string Name);
public record ManufacturedGift(string BarCode);
public record Child(string Name);