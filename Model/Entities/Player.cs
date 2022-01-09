namespace Quoridor.Model.Entities;

public class Player
{
    public readonly PlayerNumber Number;
    public int WallAmount { get; private set; }
    public Point Position { get; set; }

    public const int StartWallAmount = 10;
    public static readonly Point Player1StartPosition = new Point(4, 8);
    public static readonly Point Player2StartPosition = new Point(4, 0);

    public Player(PlayerNumber number)
    {
        Number = number;
        Position = number is PlayerNumber.First ? Player1StartPosition : Player2StartPosition;
        WallAmount = StartWallAmount;
    }

    public Player(PlayerNumber number, int wallAmount)
    {
        Number = number;
        WallAmount = wallAmount;
        Position = number is PlayerNumber.First ? Player1StartPosition : Player2StartPosition;
    }

    public Player(PlayerNumber number, int wallAmount, Point position)
    {
        Number = number;
        WallAmount = wallAmount;
        Position = position;
    }

    public bool HasWalls() =>
        WallAmount > 0;

    public void DecreaseWallAmount()
    {
        WallAmount--;
    }
}