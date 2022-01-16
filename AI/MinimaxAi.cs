using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;

namespace AI;

public class MinimaxAi : AbstractMiniMax
{
    private readonly int _maxSearchDepth;

    public MinimaxAi(IPathFinder pathfinder, int maxSearchDepth) : base(pathfinder)
    {
        _maxSearchDepth = maxSearchDepth;
    }

    public override PlayerAction ProvideNextMove(PlayerNumber playerMakingMove, Field currentField)
    {
        Player player = currentField.GetPlayer(playerMakingMove);
        List<PlayerAction> possibleActions = GetAvailableActions(playerMakingMove, currentField);
        PlayerAction bestAction = possibleActions[0];
        int bestScore = playerMakingMove is PlayerNumber.First
            ? NegativeInfinity
            : Infinity;
        foreach (var action in possibleActions)
        {
            Point previousPlayerPosition = player.Position;
            ApplyAction(action, currentField);
            int score = Minimax(currentField, playerMakingMove.Opposite(), _maxSearchDepth);
            switch (playerMakingMove)
            {
                case PlayerNumber.First when score > bestScore:
                    bestScore = score;
                    bestAction = action;
                    break;
                case PlayerNumber.Second when score < bestScore:
                    bestScore = score;
                    bestAction = action;
                    break;
            }

            RewertAction(action, previousPlayerPosition, currentField);
        }
        return bestAction;
    }

    private int Minimax(Field field, PlayerNumber botPlayerNumber, int maxDepth)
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
                result = NegativeInfinity;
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
                result = Infinity;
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
}