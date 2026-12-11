namespace Rover;

public record Result(Position Position, string Direction, string? LastScan = null);

public record Position(int X, int Y)
{
    public static Position Origin() => new(0, 0);

    public Position MoveForward(string direction)
        => direction switch
        {
            "N" => this with { Y = Y + 1 },
            "S" => this with { Y = Y - 1 },
            "E" => this with { X = X + 1 },
            "W" => this with { X = X - 1 },
            _ => this
        };

    public Position MoveBackward(string direction)
        => direction switch
        {
            "N" => this with { Y = Y - 1 },
            "S" => this with { Y = Y + 1 },
            "E" => this with { X = X - 1 },
            "W" => this with { X = X + 1 },
            _ => this
        };
}

public sealed record Rover(string Direction, Position Position)
{
    public static Result Execute(string commands)
    {
        var rover = commands.Aggregate(Start(), Execute);
        return new Result(
            rover.Position,
            rover.Direction,
            commands.Any(IsKnownCommand) ? rover.Scan() : null);
    }

    private static Rover Start() => new("N", Position.Origin());

    private static Rover Execute(Rover rover, char command)
        => command switch
        {
            'L' => rover.TurnLeft(),
            'R' => rover.TurnRight(),
            'M' => rover.MoveForward(),
            'B' => rover.MoveBackward(),
            'S' => rover,
            'T' => rover.Teleport(),
            _ => rover
        };

    private static bool IsKnownCommand(char command) => "LRMBST".Contains(command);

    private Rover TurnLeft()
    {
        string[] order = { "N", "W", "S", "E" };
        return this with { Direction = order[(Array.IndexOf(order, Direction) + 1) % 4] };
    }

    private Rover TurnRight()
    {
        string[] order = { "N", "E", "S", "W" };
        return this with { Direction = order[(Array.IndexOf(order, Direction) + 1) % 4] };
    }

    private Rover MoveForward() => this with { Position = Position.MoveForward(Direction) };

    private Rover MoveBackward() => this with { Position = Position.MoveBackward(Direction) };

    private string Scan()
    {
        if ((Position.X + Position.Y) % 4 != 0)
        {
            return "DANGER";
        }
        else
        {
            return "SAFE";
        }
    }

    private Rover Teleport() => this with { Position = Position.Origin() };
}