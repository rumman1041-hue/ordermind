using OrderMind.Dsa;

namespace OrderMind.Tests.Dsa;

public class MinHeapTests
{
    private const string Todo = "Remove Skip after you implement MinHeap";

    private static MinHeap<int> NewHeap() => new(Comparer<int>.Default);

    [Fact(Skip = Todo)]
    public void Pop_ReturnsItemsInAscendingOrder()
    {
        var heap = NewHeap();
        foreach (var n in new[] { 5, 3, 8, 1, 9, 2 }) heap.Push(n);

        var popped = new List<int>();
        while (heap.Count > 0) popped.Add(heap.Pop());

        Assert.Equal(new[] { 1, 2, 3, 5, 8, 9 }, popped);
    }

    [Fact(Skip = Todo)]
    public void Peek_ShowsSmallest_WithoutRemovingIt()
    {
        var heap = NewHeap();
        heap.Push(4);
        heap.Push(2);

        Assert.Equal(2, heap.Peek());
        Assert.Equal(2, heap.Count);
    }

    [Fact(Skip = Todo)]
    public void EmptyHeap_PeekAndPopThrowInvalidOperation()
    {
        var heap = NewHeap();

        Assert.Equal(0, heap.Count);
        Assert.Throws<InvalidOperationException>(() => heap.Peek());
        Assert.Throws<InvalidOperationException>(() => heap.Pop());
    }

    [Fact(Skip = Todo)]
    public void DuplicateValues_AreAllKept()
    {
        var heap = NewHeap();
        foreach (var n in new[] { 2, 2, 2, 1 }) heap.Push(n);

        Assert.Equal(1, heap.Pop());
        Assert.Equal(2, heap.Pop());
        Assert.Equal(2, heap.Pop());
        Assert.Equal(2, heap.Pop());
    }

    [Fact(Skip = Todo)]
    public void ReverseComparer_MakesItAMaxHeap()
    {
        var heap = new MinHeap<int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));
        foreach (var n in new[] { 1, 7, 3 }) heap.Push(n);

        Assert.Equal(7, heap.Pop());
    }

    [Fact(Skip = Todo)]
    public void ManyItems_StillSortedAfterInterleavedPushAndPop()
    {
        var heap = NewHeap();
        var rng = new Random(42);
        var expected = new List<int>();
        for (var i = 0; i < 200; i++)
        {
            var v = rng.Next(0, 1000);
            heap.Push(v);
            expected.Add(v);
            if (i % 5 == 4)
            {
                expected.Sort();
                Assert.Equal(expected[0], heap.Pop());
                expected.RemoveAt(0);
            }
        }
        expected.Sort();
        foreach (var v in expected) Assert.Equal(v, heap.Pop());
    }
}
