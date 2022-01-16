namespace Quoridor.Model.Util;

public class OneOf<V, E>
{
    private Option<V> _v = Option<V>.None;
    private Option<E> _e = Option<E>.None;
    
    public OneOf(V v)
    {
        _v = v;
    }

    public OneOf(E e)
    {
        _e = e;
    }
    
    public static implicit operator OneOf<V, E>(V v) => 
        new OneOf<V, E>(v);
    
    public static implicit operator OneOf<V, E>(E e) => 
        new OneOf<V, E>(e);


    public bool IsFirst => _v.HasValue;
    public bool IsSecond => _e.HasValue;

    public V GetFirst()
    {
        if (_v.IsEmpty)
            throw new InvalidOperationException("Object has only second value");
        return _v.Get();
    }

    public E GetSecond()
    {
        if (_e.IsEmpty)
            throw new InvalidOperationException("Object has only first value");
        return _e.Get();
    }

}