namespace Quoridor.Model.Entities;

// TODO make class more convenient to use
public abstract class Result<E>
{
    public bool IsOk { get; protected set; }
    public bool IsError => !IsOk;
    public static implicit operator Result<E>(E value) =>
        new Err<E>(value);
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
