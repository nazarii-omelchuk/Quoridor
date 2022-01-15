using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;
using Quoridor.Model.Util;

namespace AI;

public class DumbAi : IQuoridorAi
{
    private Random _random = new();
    private readonly QuoridorModel GameModel;

    public DumbAi(IPathFinder pathfinder)
    {
        GameModel = new QuoridorModel(pathfinder);
    }

    public PlayerAction ProvideNextMove(PlayerNumber playerMakingMove, Field currentField)
    {
        bool generateWall = _random.NextBool();
        if (generateWall && currentField.GetPlayer(playerMakingMove).HasWalls)
        {
            Wall wall;
            bool isWallPlaceable;
            do
            {
                wall = GenRandomWall();
                isWallPlaceable = GameModel.IsWallPlaceable(wall, currentField);
            } while (!isWallPlaceable);

            return new PlaceWall(playerMakingMove, wall);
        }

        List<Point> availableMoves = QuoridorModel
            .CalculateAvailableMovePositions(playerMakingMove, currentField)
            .ToList();
        Point chosenMovePosition = availableMoves.RandomElement().Get();
        return new MovePlayer(playerMakingMove, chosenMovePosition);

        Wall GenRandomWall()
        {
            int x = _random.Next(0, Field.Width);
            int y = _random.Next(0, Field.Height);
            Orientation orientation = _random.Next(0, 1) is 0 ? Orientation.Horizontal : Orientation.Vertical;
            return new Wall(orientation, (x, y));
        }
    }
}