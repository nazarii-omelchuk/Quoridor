using Quoridor.Model.Util;

namespace Quoridor.Model.Entities;

public class Field
{
    private const int FieldHeight = 9;
    private const int FieldWidth = 9;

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
        if (!IsValid(newPosition))
            return new Error($"{newPosition} is incorrect player position");
        Player player = GetPlayer(playerNumber);
        if (IsPointTaken(newPosition))
            return new Error($"Point {newPosition} is already taken by this or other player");
        player.Position = newPosition;
        return new Ok<Error>();

        bool IsValid(Point point) => point.X is >= 0 and < FieldWidth &&
                                     point.Y is >= 0 and < FieldHeight;

        bool IsPointTaken(Point point) => point == Player1.Position || point == Player2.Position;
    }

    private Player GetPlayer(PlayerNumber number) =>
        number is PlayerNumber.First ? Player1 : Player2;

    public Result<Error> PlaceWall(Wall newWall)
    {
        if (IsValid(newWall))
            return new Error($"Wall {newWall} is invalid wall position");
        if (OverlapsWithPlacedWall(newWall))
            return new Error($"Wall {newWall} overlaps with placed one");
        _walls.Add(newWall);
        return new Ok<Error>();
        
        bool IsValid(Wall wall) => wall.Position.X is >= 0 and < FieldWidth && 
                                   wall.Position.Y is >= 0 and < FieldHeight;
        
        bool OverlapsWithPlacedWall(Wall wall) =>
            _walls.Any(placedWall => placedWall.Position == wall.Position);
    }
}