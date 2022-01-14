namespace Quoridor.Model.Util;

public static class ListExtensions
{
    private static readonly Random _random = new Random();

    public static Option<T> RandomElement<T>(this List<T> list)
    {
        if (list.IsEmpty())
            return Option<T>.None;
        return list[_random.Next(0, list.Count)];
    }

    public static bool IsEmpty<T>(this List<T> list) =>
        !list.Any();
}