using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace AI;

public class QuoridorBot
{
    private PlayerNumber _botPlayerNumber;
    private IQuoridorAi _ai;
    private QuoridorModel? _model;

    public QuoridorBot(PlayerNumber botPlayerNumber, IQuoridorAi ai)
    {
        _ai = ai;
        _botPlayerNumber = botPlayerNumber;
    }

    public void AttachToModel(QuoridorModel model)
    {
        _model = model;
        _model.GameStartedEvent += HandleGameStarted;
        //TODO rename model action
        _model.PlayerDidSomethingEvent += HandleMoveWasMade;
    }

    private void HandleGameStarted(Field field)
    {
        if (_botPlayerNumber is PlayerNumber.First)
            MakeMove();
    }

    //TODO do something with action/move naming
    private void MakeMove()
    {
        PlayerAction move = _ai.ProvideNextMove(_botPlayerNumber, _model.Field);
        Option<Error> moveResult = _model.ApplyAction(move);
        if (moveResult.HasValue)
            throw new Exception(moveResult.Get().Message);
    }
    
    private void HandleMoveWasMade(PlayerAction action, Field _)
    {
        if (action.ActorNumber == _botPlayerNumber)
            return;
        MakeMove();
    }
}