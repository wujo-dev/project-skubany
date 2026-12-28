using System.Collections.Generic;

public abstract class AFilterRule<T>
{
    public abstract IEnumerable<T> Filter(IEnumerable<T> query);
}
