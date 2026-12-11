namespace Rover.Tests;

public class RoverSnapshot
{
    [Fact]
    public void Should_always_produce_the_same_final_state_for_the_same_inputs()
        => Assert.Equal(
            new Result(new Position(24, 4), "E", "SAFE"),
            new Rover()
                .Execute(
                    File.ReadAllText("commands")
                )
        );
}