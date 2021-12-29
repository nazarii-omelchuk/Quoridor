namespace Quoridor.Model.Entities;

public enum PlayerNumber
{
    First,
    Second
}

public static class Extensions
{
    public static PlayerNumber Opponent(PlayerNumber self)
    {
        return self == PlayerNumber.Second ? PlayerNumber.First : PlayerNumber.Second;
    }
}