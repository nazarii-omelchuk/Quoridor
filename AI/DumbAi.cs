using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace AI;

public class DumbAi
{
    private QuoridorModel _model;
    private PlayerNumber _botPlayerNumber;
    private Random _random = new();

    public DumbAi(PlayerNumber botPlayerNumber, QuoridorModel model)
    {
        _botPlayerNumber = botPlayerNumber;
        _model = model;
        model.GameStartedEvent += HandleGameStarted;
        model.PlayerDidSomethingEvent += HandleMoveWasMade;
    }

    private void HandleGameStarted(Field _)
    {
        if (_botPlayerNumber is PlayerNumber.First)
            MakeMove();
    }
    private void HandleMoveWasMade(PlayerAction action, Field _)
    {
        if (action.ActorNumber == _botPlayerNumber)
            return;
        // 
        MakeMove();
    }

    private void MakeMove()
    {
        const int GenMoveNumber = 0;
        const int genWallNumber = 1;
        int randomNumber = _random.Next(0, 2);
        if (randomNumber is genWallNumber && _model.Field.GetPlayer(_botPlayerNumber).HasWalls)
        {
            bool wallWasValid = false;
            do
            {
                int x = _random.Next(0, Field.Width);
                int y = _random.Next(0, Field.Height);
                Orientation orientation = _random.Next(0, 1) is 0 ? Orientation.Horizontal : Orientation.Vertical;
                var wall = new Wall(orientation, (x, y));
                Option<Error> placingError = _model.PlaceWall(_botPlayerNumber, wall);
                wallWasValid = placingError.IsEmpty;
            } while (!wallWasValid);
        }

        var availableMoves = QuoridorModel
            .CalculateAvailableMovePositions(_botPlayerNumber, _model.Field)
            .ToList();
        var chosenMove = availableMoves[_random.Next(0, availableMoves.Count)];
        _model.MovePlayer(_botPlayerNumber, chosenMove);
    }
}