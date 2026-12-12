// File: backend/OrderMind.Dsa/Searching.cs
// Owner: Mehreen
// Hand-written linear search and binary search.

namespace OrderMind.Dsa;

public static class Searching
{
    // ================= LINEAR SEARCH =================
    // Check items one by one from the start. Works on ANY list, sorted or not.
    // Time: O(n). Returns the index of the first match, or -1 if nothing matches.
    public static int LinearSearch<T>(IReadOnlyList<T> items, Func<T, bool> match)
    {
        if (items is null) throw new ArgumentNullException(nameof(items));
        if (match is null) throw new ArgumentNullException(nameof(match));

        for (int i = 0; i < items.Count; i++)
        {
            if (match(items[i]))
                return i;             // found: stop immediately
        }

        return -1;                    // checked everything, no match
    }

    // Same idea, but returns EVERY match (used for "name contains 'che'").
    // Two passes: first count the matches so we know the array size, then fill it.
    public static T[] LinearSearchAll<T>(IReadOnlyList<T> items, Func<T, bool> match)
    {
        if (items is null) throw new ArgumentNullException(nameof(items));
        if (match is null) throw new ArgumentNullException(nameof(match));

        int count = 0;
        for (int i = 0; i < items.Count; i++)
        {
            if (match(items[i]))
                count++;
        }

        T[] result = new T[count];
        int next = 0;
        for (int i = 0; i < items.Count; i++)
        {
            if (match(items[i]))
                result[next++] = items[i];
        }

        return result;
    }

    // ================= BINARY SEARCH =================
    // The list MUST already be sorted by the same key and comparer.
    // Look at the middle item: if the target is smaller, throw away the right half;
    // if bigger, throw away the left half. Repeat until found or nothing is left.
    // Time: O(log n). Returns the index of a match, or -1.
    //
    // keySelector picks what to compare, e.g.  p => p.Name
    // comparer decides the order, e.g. StringComparer.OrdinalIgnoreCase (null = default order)
    public static int BinarySearch<T, TKey>(
        IReadOnlyList<T> sortedItems,
        TKey target,
        Func<T, TKey> keySelector,
        IComparer<TKey>? comparer = null)
    {
        if (sortedItems is null) throw new ArgumentNullException(nameof(sortedItems));
        if (keySelector is null) throw new ArgumentNullException(nameof(keySelector));
        comparer ??= Comparer<TKey>.Default;

        int low = 0;
        int high = sortedItems.Count - 1;

        while (low <= high)
        {
            // low + (high - low) / 2 instead of (low + high) / 2 so the sum can never overflow
            int mid = low + (high - low) / 2;
            int result = comparer.Compare(keySelector(sortedItems[mid]), target);

            if (result == 0)
                return mid;           // found it
            if (result < 0)
                low = mid + 1;        // middle is too small: search the right half
            else
                high = mid - 1;       // middle is too big: search the left half
        }

        return -1;                    // low passed high: target is not in the list
    }

    // Shortcut when the items themselves are the keys (e.g. a sorted int[]).
    public static int BinarySearch<T>(IReadOnlyList<T> sortedItems, T target, IComparer<T>? comparer = null)
    {
        return BinarySearch(sortedItems, target, item => item, comparer);
    }
}