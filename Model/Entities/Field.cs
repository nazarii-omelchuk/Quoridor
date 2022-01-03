using Quoridor.Model.Util;

namespace Quoridor.Model.Entities;

public class Field
{
    public const int Height = 9;
    public const int Width = 9;

    public Player Player1 { get; }
    public Player Player2 { get; }

    public IReadOnlyCollection<Wall> Walls => _walls.AsReadOnly();
    private List<Wall> _walls = new();

    public Field(Player player1, Player player2)
    {
        Player1 = player1;
        Player2 = player2;
    }

    public Result<Error> MovePlayer(PlayerNumber playerNumber, Point newPosition)
    {
        if (!IsOnField(newPosition))
            return new Error($"{newPosition} is incorrect player position");
        Player player = GetPlayer(playerNumber);
        if (IsPointTaken(newPosition))
            return new Error($"Point {newPosition} is already taken by this or other player");
        player.Position = newPosition;
        return new Ok<Error>();

        bool IsOnField(Point point) => point.X is >= 0 and < Width &&
                                       point.Y is >= 0 and < Height;

        bool IsPointTaken(Point point) => point == Player1.Position || point == Player2.Position;
    }

    public Player GetPlayer(PlayerNumber number) =>
        number is PlayerNumber.First ? Player1 : Player2;

    public Result<Error> PlaceWall(Wall newWall)
    {
        if (!IsOnField(newWall))
            return new Error($"Wall {newWall} is invalid wall position");
        if (OverlapsWithPlacedWall(newWall))
            return new Error($"Wall {newWall} overlaps with placed one");
        _walls.Add(newWall);
        return new Ok<Error>();

        bool IsOnField(Wall wall) => wall.Position.X is >= 0 and < Width - 1 &&
                                     wall.Position.Y is >= 0 and < Height - 1;

        bool OverlapsWithPlacedWall(Wall wall) =>
            _walls.Any(placedWall => placedWall.Position == wall.Position);
    }

    public Result<List<Error>> PlaceWalls(IEnumerable<Wall> walls)
    {
        var errorList = new List<Error>();
        foreach (var wall in walls)
        {
            var placeResult = PlaceWall(wall);
            if (placeResult.IsError)
                errorList.Add(placeResult.ErrorValue());
        }

        if (errorList.Any())
            return errorList;
        return new Ok<List<Error>>();
    }
}