using ConsoleUtil;
using Quoridor.Model;
using Quoridor.Model.Entities;
using Quoridor.Model.Util;

namespace ConsoleAi;

public class View
{
    private readonly Controller _controller;
    private readonly PlayerNumber _botPlayerNumber;
    private bool _handleInput = false;

    public View(QuoridorModel model, Controller controller, PlayerNumber botPlayerNumber)
    {
        model.PlayerDidSomethingEvent += DisplayPlayerAction;
        _controller = controller;
        _botPlayerNumber = botPlayerNumber;
    }
    
    public void Start()
    {
        _handleInput = true;
        string? input;
        while (_handleInput && (input = Console.ReadLine()) is not null)
        {
            Option<Error> result = _controller.HandleInput(input);
            if (result.HasValue)
                throw new Exception(result.Get().Message);
        }
    }

    public void Stop()
    {
        _handleInput = false;
    }

    private void DisplayPlayerAction(PlayerAction action, Field field)
    {
        if (action.ActorNumber != _botPlayerNumber)
            return;
        string message = Convertor.PlayerActionToString(action);
        Console.WriteLine(message);
    }
}