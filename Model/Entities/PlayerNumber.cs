namespace Quoridor.Model.Entities;

public enum PlayerNumber
{
    First,
    Second
}

public static class PlayerNumberExtensions
{
    public static PlayerNumber Opposite(this PlayerNumber self)
    {
        return self == PlayerNumber.Second ? PlayerNumber.First : PlayerNumber.Second;
    }
}