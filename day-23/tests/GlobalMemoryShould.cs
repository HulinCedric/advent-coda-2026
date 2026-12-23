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

    [Fact]
    public void Have_the_entity_linked_to_the_most_others_as_its_heart()
    {
        var memory = new GlobalMemory(
            """
            {
              "entities": [
                { "id": "VECNA", "links": ["UD-CORE", "MIND-FLAYER"] },
                { "id": "MIND-FLAYER", "links": ["UD-CORE"] },
                { "id": "MEM-FAIL", "links": ["UD-CORE"] },
                { "id": "UD-CORE", "links": ["VECNA"] }
              ]
            }
            """);

        memory.Heart.Should().Be("UD-CORE");
    }

    [Fact]
    public void Identify_its_weaknesses()
    {
        var memory = new GlobalMemory(
            """
            {
              "entities": [
                { "id": "UD-CORE", "attributes": { "instability": 0.99 } },
                { "id": "VECNA", "attributes": { "weakness": false } },
                { "id": "MEM-PSI", "attributes": { "weakness": true } }
              ]
            }
            """);

        memory.Weaknesses.Should().Equal("MEM-PSI");
    }

    [Fact]
    public void Reveal_its_flaw_by_name()
    {
        var memory = new GlobalMemory(
            """
            {
              "entities": [
                { "id": "UD-CORE", "name": "Upside Down Core" },
                { "id": "VECNA", "name": "Vecna" },
                { "id": "MEM-FAIL", "name": "The Flaw" }
              ]
            }
            """);

        memory.Flaw.Should().Be("MEM-FAIL");
    }

    [Fact]
    public void Reveal_what_can_activate_its_flaw()
    {
        var memory = new GlobalMemory(
            """
            {
              "entities": [
                { "id": "UD-CORE", "name": "Upside Down Core", "attributes": { "instability": 0.99 } },
                { "id": "MEM-FAIL", "name": "The Flaw", "attributes": { "trigger": "HELLO_WORLD" } }
              ]
            }
            """);

        memory.FlawTrigger.Should().Be("HELLO_WORLD");
    }
}