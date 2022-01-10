using Quoridor.Model;
using Quoridor.Model.Entities;

namespace ConsoleClient;

public class View
{
    private QuoridorModel _model;
    private Controller _controller;
    private Field _field;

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


    private const string GreetingMessage =
        "Welcome to Quoridor Game!\n" +
        "Enter 'start' To start new game";
    public void Start()
    {
        Console.WriteLine(GreetingMessage);
        string? input;
        while ((input = Console.ReadLine()) is not null or "exit")
            _controller.HandleUserInput(input);
    }

    private const string AvailableCommands =
        "Available commands:\n" +
        "start - start new game\n" +
        "exit - exit" +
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
        Console.Clear();
        Console.WriteLine(FieldToString(_field));
        Console.WriteLine($"Player 1 wall amount: {_field.Player1.WallAmount} " +
                          $"Player 2 wall amount: {_field.Player2.WallAmount}");
        Console.WriteLine(AvailableCommands);
        if (information != "")
            Console.WriteLine(information);
    }

    private string FieldToString(Field field)
    {
        return field.ToString();
    }

    private void DisplayGameEnd()
    {
        Console.WriteLine("Game ended");
    }

    private void DisplayPlayerMadeAction(PlayerAction action, Field field)
    {
        var message = action switch
        {
            MovePlayer move => $"{move.ActorNumber} moved to {move.NewPosition}",
            JumpPlayer jump => $"{jump.ActorNumber} jumped to {jump.NewPosition}",
            PlaceWall placeWall => $"{placeWall.ActorNumber} placed wall {WallToString(placeWall.NewWall)}"
        };
        Redraw(information: message);
    }

    //TODo
    private string WallToString(Wall wall)
    {
        return wall.ToString();
    }

    private void DisplayPlayerWon(PlayerNumber winner)
    {
        Console.WriteLine($"Player {winner} won");
    }
}