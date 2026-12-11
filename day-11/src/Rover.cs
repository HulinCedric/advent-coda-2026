namespace Rover;

public record Result(Position Position, string Direction, string? LastScan = null);

public static class Compass
{
    public const string North = "N";
    public const string East = "E";
    public const string South = "S";
    public const string West = "W";
}

public static class ScanResult
{
    public const string Safe = "SAFE";
    public const string Danger = "DANGER";
}

public static class Command
{
    public const char TurnLeft = 'L';
    public const char TurnRight = 'R';
    public const char MoveForward = 'M';
    public const char MoveBackward = 'B';
    public const char Scan = 'S';
    public const char Teleport = 'T';
}

public record Position(int X, int Y)
{
    public static Position Origin() => new(0, 0);

    public Position MoveForward(string direction)
        => direction switch
        {
            Compass.North => this with { Y = Y + 1 },
            Compass.South => this with { Y = Y - 1 },
            Compass.East => this with { X = X + 1 },
            Compass.West => this with { X = X - 1 },
            _ => this
        };

    public Position MoveBackward(string direction)
        => direction switch
        {
            Compass.North => this with { Y = Y - 1 },
            Compass.South => this with { Y = Y + 1 },
            Compass.East => this with { X = X - 1 },
            Compass.West => this with { X = X + 1 },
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

    private static Rover Start() => new(Compass.North, Position.Origin());

    private static Rover Execute(Rover rover, char command)
        => command switch
        {
            Command.TurnLeft => rover.TurnLeft(),
            Command.TurnRight => rover.TurnRight(),
            Command.MoveForward => rover.MoveForward(),
            Command.MoveBackward => rover.MoveBackward(),
            Command.Scan => rover,
            Command.Teleport => rover.Teleport(),
            _ => rover
        };

    private static bool IsKnownCommand(char command)
        => command is Command.TurnLeft
            or Command.TurnRight
            or Command.MoveForward
            or Command.MoveBackward
            or Command.Scan
            or Command.Teleport;

    private Rover TurnLeft()
    {
        string[] order = { Compass.North, Compass.West, Compass.South, Compass.East };
        return this with { Direction = order[(Array.IndexOf(order, Direction) + 1) % 4] };
    }

    private Rover TurnRight()
    {
        string[] order = { Compass.North, Compass.East, Compass.South, Compass.West };
        return this with { Direction = order[(Array.IndexOf(order, Direction) + 1) % 4] };
    }

    private Rover MoveForward() => this with { Position = Position.MoveForward(Direction) };

    private Rover MoveBackward() => this with { Position = Position.MoveBackward(Direction) };

    private string Scan()
    {
        if ((Position.X + Position.Y) % 4 != 0)
        {
            return ScanResult.Danger;
        }
        else
        {
            return ScanResult.Safe;
        }
    }

    private Rover Teleport() => this with { Position = Position.Origin() };
}