using Quoridor.Model.Entities;

namespace AI;

public interface IQuoridorAi
{ 
    PlayerAction ProvideNextMove(PlayerNumber playerMakingMove, Field currentField);
}