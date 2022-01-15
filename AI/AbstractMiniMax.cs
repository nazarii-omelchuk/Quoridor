using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;

namespace AI;

public abstract class AbstractMiniMax: IQuoridorAi
{
    protected readonly IPathFinder _pathfinder;
    protected readonly QuoridorModel GameModel;
    protected const int Infinity = int.MaxValue;
    protected const int NegativeInfinity = Int32.MinValue;

    protected AbstractMiniMax(IPathFinder pathfinder)
    {
        _pathfinder = pathfinder;
        GameModel = new QuoridorModel(pathfinder);
    }

    public abstract PlayerAction ProvideNextMove(PlayerNumber playerMakingMove, Field currentField);

    protected int Sev(Field field)
    {
        int minPathToVictoryForPlayer1 = _pathfinder.FindShortestPathToAny(
            field.Player1.Position, QuoridorModel.Player1WinPositions, field).Get();
        int minPathToVictoryForPlayer2 = _pathfinder.FindShortestPathToAny(
            field.Player2.Position, QuoridorModel.Player2WinPositions, field).Get();
        return minPathToVictoryForPlayer2 - minPathToVictoryForPlayer1;
    }
    
    protected List<PlayerAction> GetAvailableActions(PlayerNumber playerNumber, Field field)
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
    
    protected static void ApplyAction(PlayerAction action, Field field)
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
    
    protected static void RewertAction(PlayerAction action, Point previousPlayerPosition, Field field)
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