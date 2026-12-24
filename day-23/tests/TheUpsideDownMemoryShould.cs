namespace Day23.Tests;

public class TheUpsideDownMemoryShould
{
    private static readonly GlobalMemory Memory = GlobalMemory.Parse(File.ReadAllBytes("memory.json"));

    [Fact(DisplayName = "Cartographier les entités critiques : toutes les entités de type ENTITY")]
    public void Contain_12567_critical_entities()
        => Memory.CriticalEntities().Should().HaveCount(12567);

    [Fact(DisplayName = "Trouver le cœur du système : l'entité liée aux plus d'autres entités")]
    public void Have_VECNA_as_its_heart()
        => Memory.Heart().Id.Should().Be("VECNA");

    [Fact(DisplayName = "Identifier les faiblesses : les entités contenant weakness: true")]
    public void Have_MEM_PSI_as_its_only_weakness()
        => Memory.Weaknesses().Select(entity => entity.Id).Should().Equal("MEM-PSI");

    [Fact(DisplayName = "Trouver une potentielle faille : une entité dont le nom évoque une faille (flaw)")]
    public void Have_MEM_FAIL_as_its_flaw()
        => Memory.Flaw().Id.Should().Be("MEM-FAIL");

    [Fact(DisplayName = "Comprendre la faille")]
    public void Have_a_flaw_that_makes_entities_cease_to_exist()
        => Memory.Flaw().Description().Should().Be("If memory graph collapses, entities cease to exist");

    [Fact(DisplayName = "Identifier ce qui peut activer cette faille")]
    public void Have_a_flaw_that_HELLO_WORLD_can_activate()
        => Memory.Flaw().Trigger().Should().Be("HELLO_WORLD");
}