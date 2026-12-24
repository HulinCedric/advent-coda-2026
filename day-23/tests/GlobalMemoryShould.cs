namespace Day23.Tests;

public class GlobalMemoryShould
{
    [Fact]
    public void Map_the_critical_entities()
    {
        var memory = GlobalMemory.Parse(
            """
            {
              "entities": [
                { "id": "UD-CORE", "type": "CORE" },
                { "id": "VECNA", "type": "ENTITY" },
                { "id": "MIND-FLAYER", "type": "ENTITY" }
              ]
            }
            """u8);

        memory.CriticalEntities().Select(entity => entity.Id).Should().Equal("VECNA", "MIND-FLAYER");
    }

    [Fact]
    public void Have_the_critical_entity_linked_to_the_most_others_as_its_heart()
    {
        var memory = GlobalMemory.Parse(
            """
            {
              "entities": [
                { "id": "UD-CORE", "type": "CORE", "links": ["VECNA", "MIND-FLAYER", "MEM-FAIL"] },
                { "id": "MIND-FLAYER", "type": "ENTITY", "links": ["UD-CORE", "MEM-PSI"] },
                { "id": "VECNA", "type": "ENTITY", "links": ["UD-CORE", "MEM-PSI", "MIND-FLAYER"] }
              ]
            }
            """u8);

        memory.Heart().Id.Should().Be("VECNA");
    }

    [Fact]
    public void Identify_its_weaknesses()
    {
        var memory = GlobalMemory.Parse(
            """
            {
              "entities": [
                { "id": "UD-CORE", "attributes": { "instability": 0.99 } },
                { "id": "VECNA", "attributes": { "weakness": false } },
                { "id": "MEM-PSI", "attributes": { "weakness": true } }
              ]
            }
            """u8);

        memory.Weaknesses().Select(entity => entity.Id).Should().Equal("MEM-PSI");
    }

    [Fact]
    public void Reveal_its_flaw_by_name()
    {
        var memory = GlobalMemory.Parse(
            """
            {
              "entities": [
                { "id": "UD-CORE", "name": "Upside Down Core" },
                { "id": "VECNA", "name": "Vecna" },
                { "id": "MEM-FAIL", "name": "The Flaw" }
              ]
            }
            """u8);

        memory.Flaw().Id.Should().Be("MEM-FAIL");
    }

    [Fact]
    public void Explain_its_flaw()
    {
        var memory = GlobalMemory.Parse(
            """
            {
              "entities": [
                { "id": "UD-CORE", "name": "Upside Down Core", "attributes": { "description": "Central consciousness of the Upside Down" } },
                { "id": "MEM-FAIL", "name": "The Flaw", "attributes": { "description": "If memory graph collapses, entities cease to exist" } }
              ]
            }
            """u8);

        memory.Flaw().Description().Should().Be("If memory graph collapses, entities cease to exist");
    }

    [Fact]
    public void Reveal_what_can_activate_its_flaw()
    {
        var memory = GlobalMemory.Parse(
            """
            {
              "entities": [
                { "id": "UD-CORE", "name": "Upside Down Core", "attributes": { "instability": 0.99 } },
                { "id": "MEM-FAIL", "name": "The Flaw", "attributes": { "trigger": "HELLO_WORLD" } }
              ]
            }
            """u8);

        memory.Flaw().Trigger().Should().Be("HELLO_WORLD");
    }
}