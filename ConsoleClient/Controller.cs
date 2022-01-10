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

    public Controller(QuoridorModel model)
    {
        _model = model;
        View = new View(_model, this);
    }

    public Option<Error> HandleUserInput(string input)
    {
        Option<Error> maybeError = Option<Error>.None;
        input = input.Trim();
        if (input == "start")
            _model.StartNewGame();
        else if (input == "exit")
            _model.EndGame();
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

    private Option<Error> HandleMoveCommand(string input)
    {
        throw new NotImplementedException();
    }

    private Option<Error> HandleJumpCommand(string input)
    {
        throw new NotImplementedException();
    }

    private Option<Error> HandleWallCommand(string input)
    {
        throw new NotImplementedException();
    }
}