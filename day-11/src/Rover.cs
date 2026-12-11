namespace Rover;

public record Result(Position Position, string Direction, string? LastScan = null);

public record Position(int X, int Y);

public class Rover
{
    private Position _position;
    private string direction;

    public Rover()
    {
        direction = "N";
        _position = new Position(0, 0);
    }

    public Result Execute(string commands)
    {
        string? lastResult = null;

        foreach (char command in commands)
        {
            if (command == 'L') lastResult = TurnLeft();
            if (command == 'R') lastResult = TurnRight();
            if (command == 'M') lastResult = MoveForward();
            if (command == 'B') lastResult = MoveBackward();
            if (command == 'S') lastResult = Scan();
            if (command == 'T') lastResult = Teleport();
        }

        return new Result(GetPosition(), direction, lastResult);
    }

    public string TurnLeft()
    {
        string[] order = { "N", "W", "S", "E" };
        direction = order[(Array.IndexOf(order, direction) + 1) % 4];
        return Scan();
    }

    public string TurnRight()
    {
        string[] order = { "N", "E", "S", "W" };
        direction = order[(Array.IndexOf(order, direction) + 1) % 4];
        return Scan();
    }

    public string MoveForward()
    {
        switch (direction)
        {
            case "N":
                _position = new Position(_position.X, _position.Y + 1);
                break;
            case "S":
                _position = new Position(_position.X, _position.Y - 1);
                break;
            case "E":
                _position = new Position(_position.X + 1, _position.Y);
                break;
            case "W":
                _position = new Position(_position.X - 1, _position.Y);
                break;
        }

        return Scan();
    }

    public string MoveBackward()
    {
        switch (direction)
        {
            case "N":
                _position = new Position(_position.X, _position.Y - 1);
                break;
            case "S":
                _position = new Position(_position.X, _position.Y + 1);
                break;
            case "E":
                _position = new Position(_position.X - 1, _position.Y);
                break;
            case "W":
                _position = new Position(_position.X + 1, _position.Y);
                break;
        }

        return Scan();
    }

    public string Scan()
    {
        if ((_position.X + _position.Y) % 4 != 0)
        {
            return "DANGER";
        }
        else
        {
            return "SAFE";
        }
    }

    public string Teleport()
    {
        _position = new Position(0, 0);
        return Scan();
    }

    public Position GetPosition() => _position;
}