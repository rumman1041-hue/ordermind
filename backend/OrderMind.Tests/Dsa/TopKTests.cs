using OrderMind.Dsa;

namespace OrderMind.Tests.Dsa;

public class TopKTests
{
    private const string Todo = "Remove Skip after you implement TopK";

    [Fact(Skip = Todo)]
    public void ReturnsTheKLargest_LargestFirst()
    {
        var result = TopK.Select(new[] { 5, 1, 9, 3, 7, 2 }, 3, Comparer<int>.Default);

        Assert.Equal(new[] { 9, 7, 5 }, result);
    }

    [Fact(Skip = Todo)]
    public void FewerItemsThanK_ReturnsAllOfThem_Sorted()
    {
        var result = TopK.Select(new[] { 2, 8 }, 5, Comparer<int>.Default);

        Assert.Equal(new[] { 8, 2 }, result);
    }

    [Fact(Skip = Todo)]
    public void EmptyInput_ReturnsEmptyList()
    {
        Assert.Empty(TopK.Select(Array.Empty<int>(), 5, Comparer<int>.Default));
    }

    [Fact(Skip = Todo)]
    public void KOfOne_ReturnsTheMaximum()
    {
        Assert.Equal(new[] { 42 }, TopK.Select(new[] { 3, 42, 17 }, 1, Comparer<int>.Default));
    }

    [Fact(Skip = Todo)]
    public void DuplicateValues_AreKept()
    {
        var result = TopK.Select(new[] { 4, 4, 4, 1 }, 2, Comparer<int>.Default);

        Assert.Equal(new[] { 4, 4 }, result);
    }

    [Fact(Skip = Todo)]
    public void KLessThanOne_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => TopK.Select(new[] { 1 }, 0, Comparer<int>.Default));
    }

    [Fact(Skip = Todo)]
    public void WorksWithObjectsAndACustomComparer()
    {
        var products = new (string Name, int Qty)[] { ("Sugar", 10), ("Ghee", 50), ("Pepsi", 30), ("Rice", 20) };
        var byQuantity = Comparer<(string Name, int Qty)>.Create((a, b) => a.Qty.CompareTo(b.Qty));

        var top = TopK.Select(products, 2, byQuantity);

        Assert.Equal(new[] { "Ghee", "Pepsi" }, top.Select(p => p.Name));
    }
}
