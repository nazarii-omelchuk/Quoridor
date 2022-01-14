using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;
using Quoridor.Model.Util;

namespace AI;

public class MinimaxAi
{
    private readonly QuoridorModel _model;
    private readonly PlayerNumber _botPlayerNumber;
    private int _maxSearchDepth;
    private static readonly IPathFinder PathFinder = new DijkstraPathfinder();

    public MinimaxAi(QuoridorModel model, PlayerNumber botPlayerNumber, int maxSearchDepth)
    {
        _model = model;
        _botPlayerNumber = botPlayerNumber;
        _model.GameStartedEvent += HandleGameStarted;
        _model.PlayerDidSomethingEvent += HandleMoveWasMade;
        _maxSearchDepth = maxSearchDepth;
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
        MakeMove();
    }

    private void MakeMove()
    {
        var action = ChooseOptimalAction(_model.Field, _botPlayerNumber, _maxSearchDepth);
        Option<Error> actionResult = MakeAction(action);
        if (actionResult.HasValue)
            throw new Exception(actionResult.Get().Message);
    }

    private Option<Error> MakeAction(PlayerAction action)
    {
        PlayerNumber actorNumber = action.ActorNumber;
        return action switch
        {
            MovePlayer movePlayer => _model.MovePlayer(actorNumber, movePlayer.NewPosition),
            JumpPlayer jumpPlayer => _model.MovePlayer(actorNumber, jumpPlayer.NewPosition),
            PlaceWall placeWall => _model.PlaceWall(actorNumber, placeWall.NewWall),
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, null)
        };
    }

    public static PlayerAction ChooseOptimalAction(Field field, PlayerNumber playerNumber, int maxSearchDepth=0)
    {
        Player player = field.GetPlayer(playerNumber);
        List<PlayerAction> possibleActions = GetAvailableActions(playerNumber, field);
        PlayerAction bestAction = possibleActions[0];
        int bestScore = int.MinValue;
        foreach (var action in possibleActions)
        {
            Point previousPlayerPosition = player.Position;
            ApplyAction(action, field);
            int score = Minimax(field, playerNumber, maxSearchDepth);
            if (score > bestScore)
            {
                bestScore = score;
                bestAction = action;
            }
            RewertAction(action, previousPlayerPosition, field);
        }
        return bestAction;
    }

    private static int Minimax(Field field, PlayerNumber botPlayerNumber, int maxDepth)
    {
        return RecursiveMinimax(field, botPlayerNumber, 0);

        int RecursiveMinimax(Field field, PlayerNumber playerNumber, int depth)
        {
            var player = field.GetPlayer(playerNumber);
            if (depth == maxDepth || QuoridorModel.IsOnWinPosition(player))
                return Sev(field);
            int result;
            if (playerNumber is PlayerNumber.First)
            {
                result = int.MinValue;
                foreach (var action in GetAvailableActions(playerNumber, field))
                {
                    Point lastPlayerPosition = field.GetPlayer(playerNumber).Position;
                    ApplyAction(action, field);
                    result = Math.Max(result, RecursiveMinimax(field, playerNumber.Opposite(), depth + 1));
                    RewertAction(action, lastPlayerPosition, field);
                }
            }
            else
            {
                result = int.MaxValue;
                foreach (var action in GetAvailableActions(playerNumber, field))
                {
                    Point lastPlayerPosition = field.GetPlayer(playerNumber).Position;
                    ApplyAction(action, field);
                    result = Math.Min(result, RecursiveMinimax(field, playerNumber.Opposite(), depth + 1));
                    RewertAction(action, lastPlayerPosition, field);
                }
            }
            return result;
        }
    }

    private static int Sev(Field field)
    {
        int minPathToVictoryForPlayer1 = PathFinder.FindShortestPathToAny(
            field.Player1.Position, QuoridorModel.Player1WinPositions, field).Get();
        int minPathToVictoryForPlayer2 = PathFinder.FindShortestPathToAny(
            field.Player2.Position, QuoridorModel.Player2WinPositions, field).Get();
        return minPathToVictoryForPlayer2 - minPathToVictoryForPlayer1;
    }

    private static List<PlayerAction> GetAvailableActions(PlayerNumber playerNumber, Field field)
    {
        IEnumerable<PlayerAction> movePlayerActions = QuoridorModel
            .CalculateAvailableMovePositions(playerNumber, field)
            .Select(point => new MovePlayer(playerNumber, point));
        IEnumerable<PlayerAction> jumpPlayerActions = QuoridorModel
            .CalculateAvailableJumpPositions(playerNumber, field)
            .Select(point => new JumpPlayer(playerNumber, point));
        IEnumerable<PlayerAction> placeWallActions;
        if (field.GetPlayer(playerNumber).HasWalls)
        {
            placeWallActions = QuoridorModel
                    .CalculateAvailableWallPlacements(field)
                    .Select(wall => new PlaceWall(playerNumber, wall));
        }
        else
        {
            placeWallActions = Enumerable.Empty<PlayerAction>();
        }

        var result = movePlayerActions.ToList();
        result.AddRange(jumpPlayerActions);
        result.AddRange(placeWallActions);
        return result;
    }

    private static void ApplyAction(PlayerAction action, Field field)
    {
        var actorNumber = action.ActorNumber;
        switch (action)
        {
            case MovePlayer movePlayer:
                field.MovePlayer(actorNumber, movePlayer.NewPosition);
                break;
            case JumpPlayer jumpPlayer:
                field.MovePlayer(actorNumber, jumpPlayer.NewPosition);
                break;
            case PlaceWall placeWall:
                field.PlaceWall(placeWall.NewWall);
                break;
            default:
                throw new InvalidOperationException();
        }
    }
    
    private static void RewertAction(PlayerAction action, Point previousPlayerPosition, Field field)
    {
        var actorNumber = action.ActorNumber;
        switch (action)
        {
            case MovePlayer:
                field.MovePlayer(actorNumber, previousPlayerPosition);
                break;
            case JumpPlayer:
                field.MovePlayer(actorNumber, previousPlayerPosition);
                break;
            case PlaceWall placeWall:
                field.RemoveWall(placeWall.NewWall);
                break;
            default:
                throw new InvalidOperationException();
        }
    }
}