using Quoridor.Model;

namespace ConsoleClient;

/*
 possible commands:
 start - start new game
 move - move player to 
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

    public void HandleUserInput(string input)
    {
        
    }
}