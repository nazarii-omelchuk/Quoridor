namespace Quoridor.Model.Entities;

public enum Player
{
    First,
    Second
}

public static class Extensions
{
    public static Player Opponent(Player self)
    {
        return self == Player.Second ? Player.First : Player.Second;
    }
}