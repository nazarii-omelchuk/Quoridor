using System.Text;
using ConsoleUtil;
using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace ConsoleClient;

public class View
{
    private QuoridorModel _model;
    private Controller _controller;
    private Field _field;
    private bool _takeInput;

    public View(QuoridorModel model, Controller controller)
    {
        _model = model;
        _controller = controller;
        _field = _model.Field;

        model.GameStartedEvent += DisplayGameStart;
        model.GameEndedEvent += DisplayGameEnd;
        model.PlayerDidSomethingEvent += DisplayPlayerMadeAction;
        model.PlayerWonEvent += DisplayPlayerWon;
    }

    public void Start()
    {
        _takeInput = true;
        string? input;
        while (_takeInput && (input = Console.ReadLine())  is not null)
        {
            Option<Error> commandResult = _controller.HandleUserInput(input);
            if (commandResult.HasValue)
            {
                Error error = commandResult.Get();
                Redraw(information:ErrorToString(error));

            }
        }

        string ErrorToString(Error error)
        {
            return error switch
            {
                CantMovePlayerToPosition cantMove =>
                    $"Can't move player to {Convertor.CellPositionToString(cantMove.Position)}",
                PositionNotOnField positionNotOnField =>
                    $"{Convertor.CellPositionToString(positionNotOnField.Position)} is not on field",
                PositionAlreadyTaken positionAlreadyTaken =>
                    $"{Convertor.CellPositionToString(positionAlreadyTaken.Position)} is already taken by this or other player",
                InvalidWallPosition invalidWallPosition =>
                    $"{invalidWallPosition.Wall} is invalid wall position",
                WallOverlapsWithPlacedWall wallOverlaps =>
                    $"{wallOverlaps.Wall} overlaps with placed one",
                _ => error.Message
            };
        }
    }

    public void Stop()
    {
        _takeInput = false;
    }

    private const string AvailableCommands =
        "start - start new game\n" +
        "exit - exit\n" +
        "move E8 - move player to E8\n" +
        "jump A1 - jump player to A1\n" +
        "wall V7h - place wall at V7 (h - for horizontal, v for vertical)";
    private void DisplayGameStart(Field field)
    {
        _field = field;
        Redraw();
    }

    private void Redraw(string information="")
    {
        //TODO add current player display
        Console.Clear();
        Console.Write(FieldToString(_field));
        Console.WriteLine($"Player 1 wall amount: {_field.Player1.WallAmount}; " +
                          $"Player 2 wall amount: {_field.Player2.WallAmount}");
        Console.WriteLine($"Current player is {_model.CurrentPlayer}");
        Console.WriteLine(AvailableCommands);
        if (information != "")
            Console.WriteLine(information);
    }

    public static string FieldToString(Field field)
    {
        var middle = new StringBuilder();
        foreach (var y in Enumerable.Range(0, Field.Height - 1))
        {
            var upperLine = CalculateUpperLine(y);
            var bottomLine = CalculateBottomLine(y);
            middle
                .Append(upperLine)
                .Append(bottomLine);
        }

        middle.Append(CalculateUpperLine(Field.Height - 1));
        var firstLine = new StringBuilder("    A   B   C   D   E   F   G   H   I\n");
        var lastLine =  new StringBuilder("      S   T   U   V   W   X   Y   Z\n");
        return firstLine
            .Append(middle)
            .Append(lastLine)
            .ToString();

        StringBuilder CalculateUpperLine(int y)
        {
            var upperLineMiddle = new StringBuilder();
            foreach (var x in Enumerable.Range(0, Field.Width - 1))
            {
                var cell = field.CellAt((x, y));
                var separator = cell.HasAccessibleNeighbourAt(Direction.Right) ? "│" : "█";
                char middleChar = ' ';
                if (cell.Coordinates == field.Player1.Position)
                    middleChar = '1';
                else if (cell.Coordinates == field.Player2.Position)
                    middleChar = '2';
                upperLineMiddle.Append($" {middleChar} {separator}");
            }
            return new StringBuilder()
                .Append($"{y + 1} │")
                .Append(upperLineMiddle)
                .Append("   │\n");
        }

        StringBuilder CalculateBottomLine(int y)
        {
            var bottomLineMiddle = new StringBuilder();
            foreach (var x in Enumerable.Range(0, Field.Width))
            {
                var cell = field.CellAt((x, y));
                var separator = cell.HasAccessibleNeighbourAt(Direction.Down) ? "───" : "■■■";
                bottomLineMiddle.Append($" {separator}");
            }
            return new StringBuilder()
                .Append("  ")
                .Append(bottomLineMiddle)
                .Append($"  {y + 1}\n");
        }
    }

    private void DisplayGameEnd()
    {
        Console.WriteLine("Game ended");
    }

    private void DisplayPlayerMadeAction(PlayerAction action, Field field)
    {
        var message = action switch
        {
            MovePlayer move =>
                $"{move.ActorNumber} player moved to {Convertor.CellPositionToString(move.NewPosition)}",
            JumpPlayer jump =>
                $"{jump.ActorNumber} player jumped to {Convertor.CellPositionToString(jump.NewPosition)}",
            PlaceWall placeWall =>
                $"{placeWall.ActorNumber} player placed wall {Convertor.WallToString(placeWall.NewWall)}"
        };
        Redraw(information: message);
    }

    private void DisplayPlayerWon(PlayerNumber winnerNumber)
    {
        Console.WriteLine($"{winnerNumber} player won");
    }
}