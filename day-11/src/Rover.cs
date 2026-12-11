namespace Rover;

public record Result(Position Position, string Direction, string? LastScan = null);

public closed record Direction
{
    public abstract string Code { get; }

    public abstract Direction TurnLeft();

    public abstract Direction TurnRight();
}

public sealed record North : Direction
{
    public override string Code => "N";

    public override Direction TurnLeft() => new West();

    public override Direction TurnRight() => new East();
}

public sealed record East : Direction
{
    public override string Code => "E";

    public override Direction TurnLeft() => new North();

    public override Direction TurnRight() => new South();
}

public sealed record South : Direction
{
    public override string Code => "S";

    public override Direction TurnLeft() => new East();

    public override Direction TurnRight() => new West();
}

public sealed record West : Direction
{
    public override string Code => "W";

    public override Direction TurnLeft() => new South();

    public override Direction TurnRight() => new North();
}

public closed record ScanResult
{
    public abstract string Code { get; }

    public static ScanResult At(Position position)
        => (position.X + position.Y) % 4 != 0 ? new Danger() : new Safe();
}

public sealed record Safe : ScanResult
{
    public override string Code => "SAFE";
}

public sealed record Danger : ScanResult
{
    public override string Code => "DANGER";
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
            North => this with { Y = Y + 1 },
            South => this with { Y = Y - 1 },
            East => this with { X = X + 1 },
            West => this with { X = X - 1 }
        };

    public Position MoveBackward(Direction direction)
        => direction switch
        {
            North => this with { Y = Y - 1 },
            South => this with { Y = Y + 1 },
            East => this with { X = X - 1 },
            West => this with { X = X + 1 }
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

    private static Rover Start() => new(new North(), Position.Origin());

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