namespace OrderMind.Dsa;

/// <summary>Rumman writes this. Used by ReportService.GetTopProductsAsync for the "top 5 products" list.</summary>
public static class TopK
{
    /// <summary>
    /// Returns the <paramref name="k"/> LARGEST items according to <paramref name="comparer"/>
    /// (Compare(a, b) greater than 0 means a is larger), ordered from largest to smallest.
    /// If there are fewer than k items, returns all of them. k less than 1 throws ArgumentException.
    ///
    /// Idea (in words): keep a MinHeap that never holds more than k items. For each item: if the heap has
    /// fewer than k items, push it; otherwise if it is larger than the heap's smallest (Peek), pop the smallest
    /// and push the new one. At the end pop everything (smallest first) and reverse to get largest first.
    /// Cost O(n log k), and memory O(k) however many products exist.
    /// </summary>
    public static List<T> Select<T>(IEnumerable<T> items, int k, IComparer<T> comparer)
    {
        throw new NotImplementedException("TODO (Rumman): write the Top-K using your MinHeap.");
    }
}
