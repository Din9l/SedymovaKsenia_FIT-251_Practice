using System.Collections.Generic;
using System.Linq;
using task03;
using Xunit;

namespace task03tests;

public class IteratorTests
{
    [Fact]
    public void ForwardTraversal_ReturnsAll()
    {
        var box = new CustomCollection<int> { 1, 2 };
        var list = new List<int>();
        foreach (var n in box) list.Add(n);
        Assert.Equal(new[] { 1, 2 }, list);
    }
    [Fact]
    public void ReverseTraversal_ReturnsReversed()
    {
        var box = new CustomCollection<int> { 1, 2 };
        Assert.Equal(new[] { 2, 1 }, box.GetReverseEnumerator().ToList());
    }
    [Fact]
    public void SequenceGenerator_ReturnsRange()
    {
        Assert.Equal(new[] { 5, 6, 7 }, CustomCollection<int>.GenerateSequence(5, 3).ToList());
    }

    [Fact]
    public void QueryFilterSort_ReturnsOrdered()
    {
        var box = new CustomCollection<int> { 3, 1, 2 };
        Assert.Equal(new[] { 2, 3 }, box.FilterAndSort(n => n > 1, n => n).ToList());
    }
}
