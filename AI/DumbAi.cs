using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace AI;

public class DumbAi : IQuoridorAi
{
    private Random _random = new();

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
                isWallPlaceable = QuoridorModel.IsWallPlaceable(wall, currentField);
            } while (!isWallPlaceable);

            return new PlaceWall(playerMakingMove, wall);
        }

        List<Point> availableMoves = QuoridorModel
            .CalculateAvailableMovePositions(playerMakingMove, currentField)
            .ToList();
        Point chosenMovePosition = availableMoves[_random.Next(0, availableMoves.Count)];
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