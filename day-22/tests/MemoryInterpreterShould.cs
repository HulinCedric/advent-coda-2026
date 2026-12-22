namespace Day22.Tests;

public class MemoryInterpreterShould
{
    [Theory]
    [InlineData("@ 4", 13)]
    [InlineData("@ 6", 19)]
    [InlineData("@ 715827882", 2147483647)]
    public void Apply_a_neural_amplification(string mentalOperation, int result)
        => MemoryInterpreter.Sum(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData("! 3", -10)]
    [InlineData("! 5", -12)]
    [InlineData("! 10", -17)]
    [InlineData("! 2147483641", -2147483648)]
    [InlineData("! -2147483648", 2147483641)]
    public void Apply_a_traumatic_inversion(string mentalOperation, int result)
        => MemoryInterpreter.Sum(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData("? 8", 4)]
    [InlineData("? 4", 2)]
    [InlineData("? 3", 15)]
    [InlineData("? 5", 25)]
    public void Apply_an_unstable_decision(string mentalOperation, int result)
        => MemoryInterpreter.Sum(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData("~ 20", 4)]
    [InlineData("~ 25", 5)]
    [InlineData("~ 30", 5)]
    public void Apply_a_mental_compression(string mentalOperation, int result)
        => MemoryInterpreter.Sum(mentalOperation).Should().Be(result);

    [Theory]
    [InlineData(new[] { "@ 4", "# 1" }, 26)]
    [InlineData(new[] { "@ 4", "! 3", "# 2" }, -7)]
    public void Follow_a_memorial_link(string[] memory, int sum)
        => MemoryInterpreter.Sum(memory).Should().Be(sum);

    [Theory]
    [InlineData(new[] { "4 & 3" }, 25)]
    [InlineData(new[] { "5 & 2" }, 29)]
    [InlineData(new[] { "@ 4", "# 1 & 2" }, 186)]
    [InlineData(new[] { "@ 4", "2 & # 1" }, 186)]
    [InlineData(new[] { "@ 4", "! 3", "# 1 & # 2" }, 272)]
    public void Fuse_two_memories(string[] memory, int sum)
        => MemoryInterpreter.Sum(memory).Should().Be(sum);

    [Theory]
    [InlineData(" ! 4", "malformed operation")]
    [InlineData("! ! 4", "malformed operation")]
    [InlineData("! a", "malformed operation")]
    [InlineData("!", "malformed operation")]
    [InlineData("!x4", "malformed operation")]
    [InlineData("* 4", "unknown symbol")]
    [InlineData("# 99", "link to a missing line")]
    [InlineData("~ -20", "negative value for compression")]
    [InlineData("@ 715827883", "integer overflow")]
    [InlineData("! 2147483642", "integer overflow")]
    [InlineData("? 999999999", "integer overflow")]
    [InlineData("46341 & 0", "integer overflow")]
    [InlineData("? 4000000000", "value out of integer range")]
    [InlineData("@ 6148914691236517205", "value out of integer range")]
    public void Ignore_an_unstable_line(string mentalOperation, string because)
        => MemoryInterpreter.Sum(mentalOperation).Should().Be(0, because);

    [Fact]
    public void Ignore_a_fusion_linked_to_an_invalid_line()
        => MemoryInterpreter.Sum("~ -20", "# 1 & 2").Should().Be(0);

    [Theory]
    [InlineData(new[] { "@ 4", "! 3" }, 3)]
    [InlineData(new[] { "@ 4", "! 3", "? 8", "# 1 & # 3", "~ 50", "# 99" }, 199)]
    public void Sum_the_valid_lines_of_a_memory_fragment(string[] memory, int sum)
        => MemoryInterpreter.Sum(memory).Should().Be(sum);
}