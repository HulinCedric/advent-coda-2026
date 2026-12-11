namespace Rover;

public record Result(Position Position, string Direction, string? LastScan = null);

public record Position(int X, int Y);

public class Rover
{
    private Position _position;
    private string direction;
    private int x;
    private int y;

    public Rover()
    {
        direction = "N";
        y = 0;
        x = 0;
        _position = new Position(x, y);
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
        if (direction == "N") y++;
        if (direction == "S") y--;
        if (direction == "E") x++;
        if (direction == "W") x--;
        return Scan();
    }

    public string MoveBackward()
    {
        if (direction == "N") y--;
        if (direction == "S") y++;
        if (direction == "E") x--;
        if (direction == "W") x++;
        return Scan();
    }

    public string Scan()
    {
        if ((x + y) % 4 != 0)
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
        x = 0;
        y = 0;
        return Scan();
    }

    public Position GetPosition()
    {
        return new Position(X: x, Y: y);
    }
}