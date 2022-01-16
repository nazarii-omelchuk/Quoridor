using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Pathfinding;

namespace AI;

public class MinimaxWithAlphaBetAi : AbstractMiniMax
{
    private int _maxSearchDepth;

    public MinimaxWithAlphaBetAi(IPathFinder pathfinder, int maxSearchDepth) : base(pathfinder)
    {
        _maxSearchDepth = maxSearchDepth;
    }

    public override PlayerAction ProvideNextMove(PlayerNumber playerMakingMove, Field currentField)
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

    //TODO fix this
    private int Minimax(Field field, PlayerNumber botPlayerNumber, int maxDepth)
    {
        return RecursiveMinimax(field, botPlayerNumber, 0, alpha:NegativeInfinity, beta:Infinity);

        int RecursiveMinimax(Field field, PlayerNumber playerNumber, int depth, int alpha, int beta)
        {
            var player = field.GetPlayer(playerNumber);
            if (depth == maxDepth || QuoridorModel.IsOnWinPosition(player))
                return Sev(field);
            int bestValue;
            if (playerNumber is PlayerNumber.First)
            {
                bestValue = NegativeInfinity;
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
                bestValue = Infinity;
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
}