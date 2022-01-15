using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;

namespace AI;

public class MinimaxWithAlphaBetAi : IQuoridorAi
{
    private int _maxSearchDepth;
    private readonly IPathFinder _pathfinder;
    private readonly QuoridorModel GameModel;

    public MinimaxWithAlphaBetAi(IPathFinder pathfinder, int maxSearchDepth)
    {
        _pathfinder = pathfinder;
        _maxSearchDepth = maxSearchDepth;
        GameModel = new QuoridorModel(pathfinder);
    }

    public PlayerAction ProvideNextMove(PlayerNumber playerMakingMove, Field currentField)
    {
        Player player = currentField.GetPlayer(playerMakingMove);
        List<PlayerAction> possibleActions = GetAvailableActions(playerMakingMove, currentField);
        PlayerAction bestAction = possibleActions[0];
        int bestScore = int.MinValue;
        foreach (var action in possibleActions)
        {
            Point previousPlayerPosition = player.Position;
            ApplyAction(action, currentField);
            int score = Minimax(currentField, playerMakingMove, _maxSearchDepth);
            if (score > bestScore)
            {
                bestScore = score;
                bestAction = action;
            }
            RewertAction(action, previousPlayerPosition, currentField);
        }
        return bestAction;
    }

    private int Minimax(Field field, PlayerNumber botPlayerNumber, int maxDepth)
    {
        return RecursiveMinimax(field, botPlayerNumber, 0, alpha:int.MaxValue, beta:int.MinValue);

        int RecursiveMinimax(Field field, PlayerNumber playerNumber, int depth, int alpha, int beta)
        {
            var player = field.GetPlayer(playerNumber);
            if (depth == maxDepth || QuoridorModel.IsOnWinPosition(player))
                return Sev(field);
            int bestValue;
            if (playerNumber is PlayerNumber.First)
            {
                bestValue = int.MinValue;
                foreach (var action in GetAvailableActions(playerNumber, field))
                {
                    Point lastPlayerPosition = field.GetPlayer(playerNumber).Position;
                    ApplyAction(action, field);
                    bestValue = Math.Max(
                        bestValue, 
                        RecursiveMinimax(field, playerNumber.Opposite(), depth + 1, alpha, beta));
                    RewertAction(action, lastPlayerPosition, field);

                    if (bestValue >= beta)
                        break;
                    alpha = Math.Max(alpha, bestValue);
                }
            }
            else
            {
                bestValue = int.MaxValue;
                foreach (var action in GetAvailableActions(playerNumber, field))
                {
                    Point lastPlayerPosition = field.GetPlayer(playerNumber).Position;
                    ApplyAction(action, field);
                    bestValue = Math.Min(
                        bestValue, 
                        RecursiveMinimax(field, playerNumber.Opposite(), depth + 1, alpha, beta));
                    RewertAction(action, lastPlayerPosition, field);
                    if (bestValue <= alpha)
                        break;
                    beta = Math.Min(beta, bestValue);
                }
            }
            return bestValue;
        }
    }

    private int Sev(Field field)
    {
        int minPathToVictoryForPlayer1 = _pathfinder.FindShortestPathToAny(
            field.Player1.Position, QuoridorModel.Player1WinPositions, field).Get();
        int minPathToVictoryForPlayer2 = _pathfinder.FindShortestPathToAny(
            field.Player2.Position, QuoridorModel.Player2WinPositions, field).Get();
        return minPathToVictoryForPlayer2 - minPathToVictoryForPlayer1;
    }

    private List<PlayerAction> GetAvailableActions(PlayerNumber playerNumber, Field field)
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
            placeWallActions = GameModel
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