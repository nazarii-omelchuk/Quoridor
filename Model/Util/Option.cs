namespace Quoridor.Model.Util;

public class Option<T>
{
    private T? _t;
    public bool HasValue { get; }
    public bool IsEmpty => !HasValue;

    Option()
    {
        HasValue = false;
    }

    Option(T t)
    {
        HasValue = true;
        _t = t;
    }

    public static Option<T> None => 
        new Option<T>();

    public static implicit operator Option<T>(T value) => 
        new Option<T>(value);


    public T Get()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Attempt to get value from object without it");
        return _t;
    }
}