namespace Quoridor.Model.Entities;

public abstract class Result<E>
{
    public bool IsOk { get; protected set; }
    public bool IsError => !IsOk;
}

public sealed class Ok<E> : Result<E>
{
    public Ok()
    {
        IsOk = true;
    }
}

public sealed class Err<E> : Result<E>
{
    public E Value { get; }
    public Err(E value)
    {
        IsOk = false;
        Value = value;
    }
}
