namespace Quoridor.Model.Util;

// TODO make class more convenient to use
public abstract class Result<E>
{
    public bool IsOk { get; protected set; }
    public bool IsError => !IsOk;
    public abstract E GetErrorValue();
    public static implicit operator Result<E>(E value) =>
        new Err<E>(value);
}

public sealed class Ok<E> : Result<E>
{
    public Ok()
    {
        IsOk = true;
    }

    public override E GetErrorValue()
    {
        throw new InvalidOperationException("Can't get value from OK result");
    }
}

public sealed class Err<E> : Result<E>
{
    private E _value;
    public Err(E value)
    {
        IsOk = false;
        _value = value;
    }

    public override E GetErrorValue()
    {
        return _value;
    }
}
