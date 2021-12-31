namespace Quoridor.Model.Entities;

public class Player
{
    public readonly PlayerNumber Number;
    public int WallAmount { get; }
    public Point Position { get; set; }

    public Player(PlayerNumber number, int wallAmount, Point position)
    {
        Number = number;
        WallAmount = wallAmount;
        Position = position;
    }
}