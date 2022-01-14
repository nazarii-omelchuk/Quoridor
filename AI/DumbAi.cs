using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace AI;

public class DumbAi : IQuoridorAi
{
    private Random _random = new();

    public PlayerAction ProvideNextMove(PlayerNumber playerMakingMove, Field currentField)
    {
        const int GenMoveNumber = 0;
        const int genWallNumber = 1;
        int randomNumber = _random.Next(0, 2);
        if (randomNumber is genWallNumber && currentField.GetPlayer(playerMakingMove).HasWalls)
        {
            Wall wall;
            bool isWallPlaceable = false;
            do
            {
                int x = _random.Next(0, Field.Width);
                int y = _random.Next(0, Field.Height);
                Orientation orientation = _random.Next(0, 1) is 0 ? Orientation.Horizontal : Orientation.Vertical;
                wall = new Wall(orientation, (x, y));
                isWallPlaceable = QuoridorModel.IsWallPlaceable(wall, currentField);
            } while (!isWallPlaceable);

            return new PlaceWall(playerMakingMove, wall);
        }

        List<Point> availableMoves = QuoridorModel
            .CalculateAvailableMovePositions(playerMakingMove, currentField)
            .ToList();
        Point chosenMovePosition = availableMoves[_random.Next(0, availableMoves.Count)];
        return new MovePlayer(playerMakingMove, chosenMovePosition);
    }
}