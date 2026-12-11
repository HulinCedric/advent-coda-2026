namespace Rover;

public record Result(Position Position, string Direction, string? LastScan = null);

public sealed record Direction
{
    public static readonly Direction North = new("N");
    public static readonly Direction East = new("E");
    public static readonly Direction South = new("S");
    public static readonly Direction West = new("W");

    private static readonly Direction[] Clockwise = [North, East, South, West];

    private Direction(string code) => Code = code;

    public string Code { get; }

    public Direction TurnLeft()
        => Clockwise[(Array.IndexOf(Clockwise, this) + Clockwise.Length - 1) % Clockwise.Length];

    public Direction TurnRight()
        => Clockwise[(Array.IndexOf(Clockwise, this) + 1) % Clockwise.Length];
}

public sealed record ScanResult
{
    public static readonly ScanResult Safe = new("SAFE");
    public static readonly ScanResult Danger = new("DANGER");

    private ScanResult(string code) => Code = code;

    public string Code { get; }

    public static ScanResult At(Position position)
        => (position.X + position.Y) % 4 != 0 ? Danger : Safe;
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

    public Position MoveForward(Direction direction)
        => direction switch
        {
            _ when direction == Direction.North => this with { Y = Y + 1 },
            _ when direction == Direction.South => this with { Y = Y - 1 },
            _ when direction == Direction.East => this with { X = X + 1 },
            _ when direction == Direction.West => this with { X = X - 1 },
            _ => this
        };

    public Position MoveBackward(Direction direction)
        => direction switch
        {
            _ when direction == Direction.North => this with { Y = Y - 1 },
            _ when direction == Direction.South => this with { Y = Y + 1 },
            _ when direction == Direction.East => this with { X = X - 1 },
            _ when direction == Direction.West => this with { X = X + 1 },
            _ => this
        };
}

public sealed record Rover(Direction Direction, Position Position)
{
    public static Result Execute(string commands)
    {
        var rover = commands.Aggregate(Start(), Execute);
        return new Result(
            rover.Position,
            rover.Direction.Code,
            commands.Any(IsKnownCommand) ? rover.Scan().Code : null);
    }

    private static Rover Start() => new(Direction.North, Position.Origin());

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

    private Rover TurnLeft() => this with { Direction = Direction.TurnLeft() };

    private Rover TurnRight() => this with { Direction = Direction.TurnRight() };

    private Rover MoveForward() => this with { Position = Position.MoveForward(Direction) };

    private Rover MoveBackward() => this with { Position = Position.MoveBackward(Direction) };

    private ScanResult Scan() => ScanResult.At(Position);

    private Rover Teleport() => this with { Position = Position.Origin() };
}