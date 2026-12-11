namespace Rover;

public record Result(Position Position, string Direction, string? LastScan = null);

public closed record Direction(string Code)
{
    public abstract Direction TurnLeft();

    public abstract Direction TurnRight();
}

public sealed record North() : Direction("N")
{
    public override Direction TurnLeft() => new West();

    public override Direction TurnRight() => new East();
}

public sealed record East() : Direction("E")
{
    public override Direction TurnLeft() => new North();

    public override Direction TurnRight() => new South();
}

public sealed record South() : Direction("S")
{
    public override Direction TurnLeft() => new East();

    public override Direction TurnRight() => new West();
}

public sealed record West() : Direction("W")
{
    public override Direction TurnLeft() => new South();

    public override Direction TurnRight() => new North();
}

public closed record ScanResult(string Code)
{
    private const int SafeDiagonalStep = 4;

    public static ScanResult At(Position position)
        => (position.X + position.Y) % SafeDiagonalStep != 0 ? new Danger() : new Safe();
}

public sealed record Safe() : ScanResult("SAFE");

public sealed record Danger() : ScanResult("DANGER");

public closed record Command(char Code)
{
    private static readonly Command[] All =
        [new TurnLeft(), new TurnRight(), new MoveForward(), new MoveBackward(), new Scan(), new Teleport()];

    public static IReadOnlyList<Command> From(string codes)
        => codes.Select(code => All.FirstOrDefault(command => command.Code == code))
            .OfType<Command>()
            .ToList();

    public abstract Rover Execute(Rover rover);
}

public sealed record TurnLeft() : Command('L')
{
    public override Rover Execute(Rover rover) => rover.TurnLeft();
}

public sealed record TurnRight() : Command('R')
{
    public override Rover Execute(Rover rover) => rover.TurnRight();
}

public sealed record MoveForward() : Command('M')
{
    public override Rover Execute(Rover rover) => rover.MoveForward();
}

public sealed record MoveBackward() : Command('B')
{
    public override Rover Execute(Rover rover) => rover.MoveBackward();
}

public sealed record Scan() : Command('S')
{
    public override Rover Execute(Rover rover) => rover;
}

public sealed record Teleport() : Command('T')
{
    public override Rover Execute(Rover rover) => rover.Teleport();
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
        var knownCommands = Command.From(commands);
        var rover = knownCommands.Aggregate(Start(), (rover, command) => command.Execute(rover));
        return new Result(
            rover.Position,
            rover.Direction.Code,
            knownCommands.Count != 0 ? rover.Scan().Code : null);
    }

    private static Rover Start() => new(new North(), Position.Origin());

    public Rover TurnLeft() => this with { Direction = Direction.TurnLeft() };

    public Rover TurnRight() => this with { Direction = Direction.TurnRight() };

    public Rover MoveForward() => this with { Position = Position.MoveForward(Direction) };

    public Rover MoveBackward() => this with { Position = Position.MoveBackward(Direction) };

    private ScanResult Scan() => ScanResult.At(Position);

    public Rover Teleport() => this with { Position = Position.Origin() };
}