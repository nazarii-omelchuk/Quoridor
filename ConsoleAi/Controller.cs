using ConsoleUtil;
using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace ConsoleAi;

public class Controller
{
    private QuoridorModel _model;
    private View _view;
    private PlayerNumber _botPlayerNumber;

    public Controller(QuoridorModel model, PlayerNumber botPlayerNumber)
    {
        _model = model;
        _botPlayerNumber = botPlayerNumber;
        _view = new View(model, this, botPlayerNumber);
    }
    
    public void Start()
    {
        _model.StartNewGame();
        _view.Start();
    }

    public Option<Error> HandleInput(string input)
    {
        PlayerNumber opponent = _botPlayerNumber.Opposite();
        OneOf<PlayerAction, Error> maybeAction = Convertor.StringToPlayerAction(input, _botPlayerNumber.Opposite());
        PlayerAction action = maybeAction.GetFirst();
        Option<Error> result = action switch
        {
            MovePlayer movePlayer => _model.MovePlayer(opponent, movePlayer.NewPosition),
            JumpPlayer jumpPlayer => _model.JumpPlayer(opponent, jumpPlayer.NewPosition),
            PlaceWall placeWall => _model.PlaceWall(opponent, placeWall.NewWall)
        };
        return result;
    }


}