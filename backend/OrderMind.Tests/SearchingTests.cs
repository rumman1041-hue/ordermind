// File: backend/OrderMind.Tests/SearchingTests.cs
// Owner: Mehreen

using OrderMind.Dsa;
using Xunit;

namespace OrderMind.Tests;

public class SearchingTests
{
    private sealed record Item(string Name, decimal Price);

    // ---------- Linear search ----------

    [Theory]
    [InlineData(7, 0)]    // first
    [InlineData(3, 2)]    // middle
    [InlineData(9, 4)]    // last
    public void LinearSearch_FindsFirstMiddleLast(int target, int expectedIndex)
    {
        int[] numbers = { 7, 1, 3, 8, 9 };   // NOT sorted: linear search does not care

        int index = Searching.LinearSearch(numbers, n => n == target);

        Assert.Equal(expectedIndex, index);
    }

    [Fact]
    public void LinearSearch_NotFound_ReturnsMinusOne()
    {
        int[] numbers = { 7, 1, 3 };

        Assert.Equal(-1, Searching.LinearSearch(numbers, n => n == 100));
    }

    [Fact]
    public void LinearSearch_EmptyList_ReturnsMinusOne()
    {
        Assert.Equal(-1, Searching.LinearSearch(new int[0], n => n == 1));
    }

    [Fact]
    public void LinearSearchAll_ReturnsEveryMatchInOrder()
    {
        string[] names = { "Cheeni", "Atta", "Cheeni Brown", "Ghee" };

        string[] found = Searching.LinearSearchAll(names,
            n => n.Contains("chee", StringComparison.OrdinalIgnoreCase));

        Assert.Equal(new[] { "Cheeni", "Cheeni Brown" }, found);
    }

    [Fact]
    public void LinearSearchAll_NoMatch_ReturnsEmptyArray()
    {
        string[] names = { "Atta", "Ghee" };

        Assert.Empty(Searching.LinearSearchAll(names, n => n == "Daal"));
    }

    // ---------- Binary search ----------

    [Fact]
    public void BinarySearch_FindsEveryItem()
    {
        int[] sorted = { 2, 5, 8, 12, 16, 23, 38, 56, 72, 91 };

        for (int i = 0; i < sorted.Length; i++)
            Assert.Equal(i, Searching.BinarySearch(sorted, sorted[i]));
    }

    [Theory]
    [InlineData(1)]     // smaller than everything
    [InlineData(10)]    // between two items
    [InlineData(100)]   // bigger than everything
    public void BinarySearch_NotFound_ReturnsMinusOne(int target)
    {
        int[] sorted = { 2, 5, 8, 12, 16 };

        Assert.Equal(-1, Searching.BinarySearch(sorted, target));
    }

    [Fact]
    public void BinarySearch_EmptyAndSingleItem()
    {
        Assert.Equal(-1, Searching.BinarySearch(new int[0], 5));
        Assert.Equal(0, Searching.BinarySearch(new[] { 5 }, 5));
        Assert.Equal(-1, Searching.BinarySearch(new[] { 5 }, 6));
    }

    [Fact]
    public void BinarySearch_ByProductName_IgnoringCase()
    {
        // Sorted by name, ignoring case (same comparer as the search uses).
        Item[] products =
        {
            new("Atta", 1200m),
            new("Basmati", 3400m),
            new("cheeni", 7500m),
            new("Ghee", 2600m),
        };

        int index = Searching.BinarySearch(products, "GHEE", p => p.Name, StringComparer.OrdinalIgnoreCase);

        Assert.Equal(3, index);
    }
}