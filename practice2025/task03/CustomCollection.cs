using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace task03;

public class CustomCollection<T> : IEnumerable<T>
{
    private readonly List<T> _data = new();
    public void Add(T value) => _data.Add(value);
    public bool Remove(T value) => _data.Remove(value);
    public IEnumerator<T> GetEnumerator() => _data.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public IEnumerable<T> GetReverseEnumerator()
    {
        for (int idx = _data.Count - 1; idx >= 0; idx--)
            yield return _data[idx];
    }
    public static IEnumerable<int> GenerateSequence(int first, int length)
    {
        for (int step = 0; step < length; step++)
            yield return first + step;
    }

    public IEnumerable<T> FilterAndSort(Func<T, bool> check, Func<T, IComparable> orderBy) =>
        _data.Where(check).OrderBy(orderBy);
}
