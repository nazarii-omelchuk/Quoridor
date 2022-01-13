using ConsoleUtil;
using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace ConsoleClient;

/*
"Available commands:\n" +
"start - start new game\n" +
"exit - exit" +
"move E8 - move player to E8\n" +
"jump A1 - jump player to A1\n" +
"wall V7h - place wall at V7 (h - for horizontal, v for vertical)";
 */
public class Controller
{
    private QuoridorModel _model;
    public View View { get; }
    private bool _isInSinglePlayerMode;
    private PlayerNumber? _playerNumber;

    public Controller(QuoridorModel model, bool isInSinglePlayerMode, PlayerNumber? playerNumber=null)
    {
        _model = model;
        View = new View(_model, this);
        if (isInSinglePlayerMode && playerNumber is null)
        {
            throw new ArgumentException("Must provide player number if controller works in sing player mode");
        }

        _isInSinglePlayerMode = isInSinglePlayerMode;
        _playerNumber = playerNumber;
    }

    public Option<Error> HandleUserInput(string input)
    {
        Option<Error> maybeError = Option<Error>.None;
        input = input.Trim();
        if (input == "start")
            _model.StartNewGame();
        else if (input == "exit")
            maybeError = HandleExitCommand();
        else
            maybeError = HandlePlayerActionCommand(input, GetPlayerNumber());
        return maybeError;
    }

    private Option<Error> HandlePlayerActionCommand(string input, PlayerNumber playerNumber)
    {
        OneOf<PlayerAction, Error> maybeAction = Convertor.StringToPlayerAction(input, playerNumber);
        if (maybeAction.IsSecond)
            return maybeAction.GetSecond();
        var action = maybeAction.GetFirst();
        return ApplyAction(action);
    }

    private Option<Error> ApplyAction(PlayerAction action)
    {
        PlayerNumber actorNumber = action.ActorNumber;
        Option<Error> result = action switch
        {
            MovePlayer movePlayer => _model.MovePlayer(actorNumber, movePlayer.NewPosition),
            JumpPlayer jumpPlayer => _model.JumpPlayer(actorNumber, jumpPlayer.NewPosition),
            PlaceWall placeWall => _model.PlaceWall(actorNumber, placeWall.NewWall)
        };
        return result;
    }

    private Option<Error> HandleExitCommand()
    {
        _model.EndGame();
        View.Stop();
        return Option<Error>.None;
    }

    private PlayerNumber GetPlayerNumber()
    {
        return _isInSinglePlayerMode
            ? (PlayerNumber) _playerNumber
            : _model.CurrentPlayer;
    }
}