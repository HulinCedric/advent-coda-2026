namespace Day23.Tests;

public class GlobalMemoryShould
{
    [Fact]
    public void Map_the_critical_entities()
    {
        var memory = new GlobalMemory([
            new Entity("UD-CORE", "CORE"),
            new Entity("VECNA", "ENTITY"),
            new Entity("MIND-FLAYER", "ENTITY")
        ]);

        memory.CriticalEntities.Should().Equal(
            new Entity("VECNA", "ENTITY"),
            new Entity("MIND-FLAYER", "ENTITY"));
    }
}