namespace Day23.Tests;

public class GlobalMemoryShould
{
    [Fact]
    public void Map_the_critical_entities()
    {
        var memory = new GlobalMemory(
            """
            {
              "entities": [
                { "id": "UD-CORE", "type": "CORE" },
                { "id": "VECNA", "type": "ENTITY" },
                { "id": "MIND-FLAYER", "type": "ENTITY" }
              ]
            }
            """);

        memory.CriticalEntities.Should().Equal("VECNA", "MIND-FLAYER");
    }
}