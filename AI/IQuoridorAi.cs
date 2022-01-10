using Quoridor.Model;
using Quoridor.Model.Entities;

namespace AI;

public interface IQuoridorAi
{
    void SetModel(QuoridorModel model);
    PlayerAction GetNextMove();
}