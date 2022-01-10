using Quoridor.Model;

namespace ConsoleClient;

public class View
{
    private QuoridorModel _model;
    private Controller _controller;

    public View(QuoridorModel model, Controller controller)
    {
        _model = model;
        _controller = controller;
    }

    public void Start()
    {
        
    }
}