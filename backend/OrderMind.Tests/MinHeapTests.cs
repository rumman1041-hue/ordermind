// File: backend/OrderMind.Tests/MinHeapTests.cs
// Owner: Mehreen

using OrderMind.Dsa;
using Xunit;

namespace OrderMind.Tests;

public class MinHeapTests
{
    // Same shape as the low-stock use: priority = StockQty - MinStock (most negative = most short).
    private sealed record Item(string Name, int StockQty, int MinStock)
    {
        public int Shortfall => StockQty - MinStock;
    }

    private static readonly IComparer<Item> MostShortFirst = Comparer<Item>.Create((a, b) =>
    {
        int result = a.Shortfall.CompareTo(b.Shortfall);
        return result != 0 ? result : string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
    });

    private static int[] ExtractAll(MinHeap<int> heap)
    {
        int[] result = new int[heap.Count];
        for (int i = 0; i < result.Length; i++)
            result[i] = heap.ExtractMin();
        return result;
    }

    [Fact]
    public void NewHeap_IsEmpty()
    {
        var heap = new MinHeap<int>();

        Assert.True(heap.IsEmpty);
        Assert.Equal(0, heap.Count);
    }

    [Fact]
    public void EmptyHeap_PeekAndExtract_Throw()
    {
        var heap = new MinHeap<int>();

        Assert.Throws<InvalidOperationException>(() => heap.Peek());
        Assert.Throws<InvalidOperationException>(() => heap.ExtractMin());
    }

    [Fact]
    public void TryExtractMin_Empty_ReturnsFalse()
    {
        var heap = new MinHeap<int>();

        Assert.False(heap.TryExtractMin(out _));
    }

    [Fact]
    public void Insert_ThenExtract_ComesOutSmallestFirst()
    {
        var heap = new MinHeap<int>();
        foreach (int n in new[] { 5, 3, 8, 1, 9, 2 })
            heap.Insert(n);

        Assert.Equal(new[] { 1, 2, 3, 5, 8, 9 }, ExtractAll(heap));
        Assert.True(heap.IsEmpty);
    }

    [Fact]
    public void Peek_ShowsSmallest_WithoutRemoving()
    {
        var heap = new MinHeap<int>();
        heap.Insert(7);
        heap.Insert(4);

        Assert.Equal(4, heap.Peek());
        Assert.Equal(2, heap.Count);
    }

    [Fact]
    public void Duplicates_AllComeOut()
    {
        var heap = new MinHeap<int>();
        foreach (int n in new[] { 3, 1, 3, 1, 2 })
            heap.Insert(n);

        Assert.Equal(new[] { 1, 1, 2, 3, 3 }, ExtractAll(heap));
    }

    [Fact]
    public void Grows_PastStartingCapacity()
    {
        var heap = new MinHeap<int>(capacity: 2);
        for (int i = 100; i > 0; i--)
            heap.Insert(i);

        Assert.Equal(100, heap.Count);
        Assert.Equal(1, heap.Peek());
    }

    [Fact]
    public void InsertAndExtract_Mixed_StaysCorrect()
    {
        var heap = new MinHeap<int>();
        heap.Insert(10);
        heap.Insert(4);
        Assert.Equal(4, heap.ExtractMin());
        heap.Insert(1);
        heap.Insert(7);
        Assert.Equal(1, heap.ExtractMin());
        Assert.Equal(7, heap.ExtractMin());
        Assert.Equal(10, heap.ExtractMin());
    }

    [Fact]
    public void BuildFromList_Heapify_GivesSortedOutput()
    {
        var heap = new MinHeap<int>(new[] { 9, 4, 7, 1, 8, 2, 6, 3, 5 });

        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, ExtractAll(heap));
    }

    [Fact]
    public void BuildFromEmptyList_Works()
    {
        var heap = new MinHeap<int>(Array.Empty<int>());

        Assert.True(heap.IsEmpty);
        heap.Insert(3);
        Assert.Equal(3, heap.Peek());
    }

    [Fact]
    public void ReversedComparer_MakesAMaxHeap()
    {
        var biggestFirst = Comparer<int>.Create((a, b) => b.CompareTo(a));
        var heap = new MinHeap<int>(biggestFirst);
        foreach (int n in new[] { 5, 3, 8, 1 })
            heap.Insert(n);

        Assert.Equal(new[] { 8, 5, 3, 1 }, ExtractAll(heap));
    }

    [Fact]
    public void RandomNumbers_MatchSortedOrder()
    {
        var random = new Random(7);
        int[] numbers = new int[1000];
        for (int i = 0; i < numbers.Length; i++)
            numbers[i] = random.Next(-5000, 5000);

        var byInsert = new MinHeap<int>();
        foreach (int n in numbers)
            byInsert.Insert(n);
        var byHeapify = new MinHeap<int>(numbers);

        int[] expected = (int[])numbers.Clone();
        Array.Sort(expected);                     // .NET sort used ONLY to check the answer

        Assert.Equal(expected, ExtractAll(byInsert));
        Assert.Equal(expected, ExtractAll(byHeapify));
    }

    [Fact]
    public void LowStock_MostShortProductComesFirst()
    {
        var heap = new MinHeap<Item>(MostShortFirst);
        heap.Insert(new Item("Ghee 5L", StockQty: 3, MinStock: 4));      // short by 1
        heap.Insert(new Item("Atta 20kg", StockQty: 2, MinStock: 10));   // short by 8
        heap.Insert(new Item("Daal 1kg", StockQty: 5, MinStock: 5));     // exactly at minimum
        heap.Insert(new Item("Cheeni 50kg", StockQty: 0, MinStock: 5));  // short by 5

        Assert.Equal("Atta 20kg", heap.ExtractMin().Name);
        Assert.Equal("Cheeni 50kg", heap.ExtractMin().Name);
        Assert.Equal("Ghee 5L", heap.ExtractMin().Name);
        Assert.Equal("Daal 1kg", heap.ExtractMin().Name);
    }
}
