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
        else if (input.StartsWith("move"))
            maybeError = HandleMoveCommand(input);
        else if (input.StartsWith("jump"))
            maybeError = HandleJumpCommand(input);
        else if (input.StartsWith("wall"))
            maybeError = HandleWallCommand(input);
        else
            maybeError = new Error("Incorrect command");
        return maybeError;
    }

    private Option<Error> HandleExitCommand()
    {
        _model.EndGame();
        View.Stop();
        return Option<Error>.None;
    }

    private Option<Error> HandleMoveCommand(string command)
    {
        command = command.Substring("move".Length)
            .TrimStart()
            .ToUpper();
        Option<Point> newPosition = Convertor.StringCellToPoint(command);
        if (newPosition.IsEmpty)
            return new Error("Incorrect point format");
        return _model.MovePlayer(GetPlayerNumber(), newPosition.Get());
    }

    private Option<Error> HandleJumpCommand(string command)
    {
        command = command.Substring("jump".Length)
            .TrimStart();
        Option<Point> newPosition = Convertor.StringCellToPoint(command);
        if (newPosition.IsEmpty)
            return new Error("Incorrect point format");
        return _model.JumpPlayer(GetPlayerNumber(), newPosition.Get());
    }

    private Option<Error> HandleWallCommand(string command)
    {
        command = command.Substring("wall".Length)
            .TrimStart()
            .ToUpper();
        Option<Wall> wall = Convertor.StringWallToWall(command);
        if (wall.IsEmpty)
            return new Error("Incorrect wall format");
        return _model.PlaceWall(GetPlayerNumber(), wall.Get());
    }

    private PlayerNumber GetPlayerNumber()
    {
        return _isInSinglePlayerMode
            ? (PlayerNumber) _playerNumber
            : _model.CurrentPlayer;
    }
}