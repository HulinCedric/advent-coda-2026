namespace Day23.Tests;

public class TheUpsideDownMemoryShould
{
    [Fact]
    public void Contain_12567_critical_entities()
        => GlobalMemory.Parse(File.ReadAllBytes("memory.json")).CriticalEntities().Should().HaveCount(12567);

    [Fact]
    public void Have_VECNA_as_its_heart()
        => GlobalMemory.Parse(File.ReadAllBytes("memory.json")).Heart().Id.Should().Be("VECNA");

    [Fact]
    public void Have_MEM_PSI_as_its_only_weakness()
        => GlobalMemory.Parse(File.ReadAllBytes("memory.json")).Weaknesses().Select(entity => entity.Id).Should().Equal("MEM-PSI");

    [Fact]
    public void Have_MEM_FAIL_as_its_flaw()
        => GlobalMemory.Parse(File.ReadAllBytes("memory.json")).Flaw().Id.Should().Be("MEM-FAIL");

    [Fact]
    public void Have_a_flaw_that_makes_entities_cease_to_exist()
        => GlobalMemory.Parse(File.ReadAllBytes("memory.json")).Flaw().Description().Should().Be("If memory graph collapses, entities cease to exist");

    [Fact]
    public void Have_a_flaw_that_HELLO_WORLD_can_activate()
        => GlobalMemory.Parse(File.ReadAllBytes("memory.json")).Flaw().Trigger().Should().Be("HELLO_WORLD");
}