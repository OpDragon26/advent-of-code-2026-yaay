namespace AOC2026.Lib;

public class Counter<T> : Dictionary<T, int>
{
    public void AddCount(T item)
    {
        if (!TryAdd(item, 1))
            this[item] += 1;
    }
}