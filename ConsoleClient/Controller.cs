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
        Option<Point> newPosition = StringCellToPoint(command);
        if (newPosition.IsEmpty)
            return new Error("Incorrect point format");
        return _model.MovePlayer(GetPlayerNumber(), newPosition.Get());
    }

    private Option<Error> HandleJumpCommand(string command)
    {
        command = command.Substring("jump".Length)
            .TrimStart();
        Option<Point> newPosition = StringCellToPoint(command);
        if (newPosition.IsEmpty)
            return new Error("Incorrect point format");
        return _model.JumpPlayer(GetPlayerNumber(), newPosition.Get());
    }

    private Option<Error> HandleWallCommand(string command)
    {
        command = command.Substring("wall".Length)
            .TrimStart()
            .ToUpper();
        Option<Wall> wall = StringWallToWall(command);
        if (wall.IsEmpty)
            return new Error("Incorrect wall format");
        return _model.PlaceWall(GetPlayerNumber(), wall.Get());
    }

    private const int CellCoordinatesLenght = 2;
    private static readonly Dictionary<string, int> CellXLetterToNumber = new()
    {
        {"A", 0}, {"B", 1}, {"C", 2}, {"D", 3}, {"E", 4}, {"F", 5}, {"G", 6}, {"H", 7}, {"I", 8}

    };
    private Option<Point> StringCellToPoint(string stringCell)
    {
        if (stringCell.Length is not CellCoordinatesLenght)
            return Option<Point>.None;
        var stringX = stringCell[0].ToString();
        var stringY = stringCell[1].ToString();
        int x;
        if (!CellXLetterToNumber.TryGetValue(stringX, out x))
            return Option<Point>.None;
        int y;
        if (!int.TryParse(stringY, out y))
            return Option<Point>.None;
        //conversion to indexation from 0
        y--;
        return new Point(x, y);
    }


    private const int WallCoordinatesLenght = 3;
    private static readonly Dictionary<string, int> WallStringXToNumber = new()
    {
        {"S", 0}, {"T", 1}, {"U", 2}, {"V", 3}, {"W", 4}, {"X", 5}, {"Y", 6}, {"Z", 7}
    };
    private static Option<Wall> StringWallToWall(string stringWall)
    {
        if (stringWall.Length is not WallCoordinatesLenght)
            return Option<Wall>.None;
        string stringX = stringWall[0].ToString();
        string stringY = stringWall[1].ToString();
        string stringOrientation = stringWall[2].ToString();
        int x, y;
        Orientation wallOrientation;
        if (!WallStringXToNumber.TryGetValue(stringX, out x))
            return Option<Wall>.None;
        if (!int.TryParse(stringY, out y))
            return Option<Wall>.None;
        //conversion to indexation from 0
        y--;
        if (stringOrientation is "H")
            wallOrientation = Orientation.Horizontal;
        else if (stringOrientation is "V")
            wallOrientation = Orientation.Vertical;
        else
            return Option<Wall>.None;
        return new Wall(wallOrientation, (x, y));
    }

    private PlayerNumber GetPlayerNumber()
    {
        return _isInSinglePlayerMode
            ? (PlayerNumber) _playerNumber
            : _model.CurrentPlayer;
    }
}