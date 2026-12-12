// File: backend/OrderMind.Tests/SortingTests.cs
// Owner: Mehreen

using OrderMind.Dsa;
using Xunit;

namespace OrderMind.Tests;

public class SortingTests
{
    private sealed record Item(string Name, decimal Price);

    // The same inputs are used for both sorts.
    public static TheoryData<int[]> Cases => new()
    {
        new int[0],                          // empty
        new[] { 5 },                         // one item
        new[] { 1, 2, 3, 4, 5 },             // already sorted
        new[] { 5, 4, 3, 2, 1 },             // reverse sorted
        new[] { 3, 1, 3, 2, 1, 3 },          // duplicates
        new[] { 10, -2, 7, 0, 7, 99, -50 },  // negatives and mixed
    };

    // Expected answer made with .NET's own sort. Used ONLY in tests, to check our sorts.
    private static int[] Expected(int[] input)
    {
        int[] copy = (int[])input.Clone();
        Array.Sort(copy);
        return copy;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MergeSort_SortsCorrectly(int[] input)
    {
        Assert.Equal(Expected(input), Sorting.MergeSort(input));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void QuickSort_SortsCorrectly(int[] input)
    {
        Assert.Equal(Expected(input), Sorting.QuickSort(input));
    }

    [Fact]
    public void Sorts_DoNotChangeTheOriginalArray()
    {
        int[] input = { 3, 1, 2 };

        Sorting.MergeSort(input);
        Sorting.QuickSort(input);

        Assert.Equal(new[] { 3, 1, 2 }, input);
    }

    [Fact]
    public void Sorts_LargeRandomArray()
    {
        var random = new Random(42);          // fixed seed: same numbers every run
        int[] input = new int[1000];
        for (int i = 0; i < input.Length; i++)
            input[i] = random.Next(-10000, 10000);

        Assert.Equal(Expected(input), Sorting.MergeSort(input));
        Assert.Equal(Expected(input), Sorting.QuickSort(input));
    }

    [Fact]
    public void BothSorts_ByPriceDescending_WithComparer()
    {
        Item[] products =
        {
            new("Atta", 1200m),
            new("Cheeni", 7500m),
            new("Ghee", 2600m),
        };
        var byPriceDesc = Comparer<Item>.Create((a, b) => b.Price.CompareTo(a.Price));

        string[] merge = Names(Sorting.MergeSort(products, byPriceDesc));
        string[] quick = Names(Sorting.QuickSort(products, byPriceDesc));

        Assert.Equal(new[] { "Cheeni", "Ghee", "Atta" }, merge);
        Assert.Equal(new[] { "Cheeni", "Ghee", "Atta" }, quick);
    }

    [Fact]
    public void MergeSort_ByName_IgnoringCase()
    {
        string[] names = { "cheeni", "Atta", "ghee", "Basmati" };

        string[] sorted = Sorting.MergeSort(names, StringComparer.OrdinalIgnoreCase);

        Assert.Equal(new[] { "Atta", "Basmati", "cheeni", "ghee" }, sorted);
    }

    [Fact]
    public void MergeSort_IsStable_EqualItemsKeepTheirOrder()
    {
        Item[] products =
        {
            new("First 100", 100m),
            new("Only 50", 50m),
            new("Second 100", 100m),
            new("Third 100", 100m),
        };
        var byPrice = Comparer<Item>.Create((a, b) => a.Price.CompareTo(b.Price));

        string[] sorted = Names(Sorting.MergeSort(products, byPrice));

        Assert.Equal(new[] { "Only 50", "First 100", "Second 100", "Third 100" }, sorted);
    }

    private static string[] Names(Item[] items)
    {
        string[] names = new string[items.Length];
        for (int i = 0; i < items.Length; i++)
            names[i] = items[i].Name;
        return names;
    }
}