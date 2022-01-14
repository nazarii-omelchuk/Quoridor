namespace Quoridor.Model.Util;

public static class RandomExtensions
{
    public static bool NextBool(this Random r, double trueProbability = 0.5) =>
        r.NextDouble() < trueProbability;

}