// File: backend/OrderMind.Dsa/Sorting.cs
// Owner: Mehreen
// Hand-written merge sort and quick sort.
// Both return a NEW sorted array and never change the list you pass in.
// The comparer decides the order, so the same code sorts products by name, price or stock.

namespace OrderMind.Dsa;

public static class Sorting
{
    // ================= MERGE SORT =================
    // Divide: split the array in half again and again until each piece has 1 item.
    // Conquer: merge the pieces back together in order.
    // Time: O(n log n) always. Extra memory: O(n). STABLE: equal items keep their order.
    public static T[] MergeSort<T>(IReadOnlyList<T> items, IComparer<T>? comparer = null)
    {
        if (items is null) throw new ArgumentNullException(nameof(items));
        comparer ??= Comparer<T>.Default;

        T[] result = CopyToArray(items);
        if (result.Length < 2)
            return result;            // 0 or 1 item is already sorted

        T[] temp = new T[result.Length];   // one helper array, reused by every merge
        MergeSortRange(result, temp, 0, result.Length - 1, comparer);
        return result;
    }

    private static void MergeSortRange<T>(T[] a, T[] temp, int left, int right, IComparer<T> comparer)
    {
        if (left >= right)
            return;                   // one item: nothing to do

        int mid = left + (right - left) / 2;
        MergeSortRange(a, temp, left, mid, comparer);        // sort left half
        MergeSortRange(a, temp, mid + 1, right, comparer);   // sort right half
        Merge(a, temp, left, mid, right, comparer);          // join the two sorted halves
    }

    // Both halves a[left..mid] and a[mid+1..right] are already sorted.
    // Repeatedly take the smaller front item of the two halves.
    private static void Merge<T>(T[] a, T[] temp, int left, int mid, int right, IComparer<T> comparer)
    {
        int i = left;        // front of left half
        int j = mid + 1;     // front of right half
        int k = left;        // next free spot in temp

        while (i <= mid && j <= right)
        {
            // "<=" takes from the LEFT half when equal: this is what makes merge sort stable
            if (comparer.Compare(a[i], a[j]) <= 0)
                temp[k++] = a[i++];
            else
                temp[k++] = a[j++];
        }

        while (i <= mid) temp[k++] = a[i++];       // copy what is left of the left half
        while (j <= right) temp[k++] = a[j++];     // copy what is left of the right half

        for (k = left; k <= right; k++)            // copy the merged part back
            a[k] = temp[k];
    }

    // ================= QUICK SORT =================
    // Pick a pivot. Move everything smaller than the pivot to its left and the rest
    // to its right (partition). The pivot is now in its final place.
    // Then quick sort the left part and the right part.
    // Time: O(n log n) on average, O(n^2) in the worst case. Extra memory: small. NOT stable.
    public static T[] QuickSort<T>(IReadOnlyList<T> items, IComparer<T>? comparer = null)
    {
        if (items is null) throw new ArgumentNullException(nameof(items));
        comparer ??= Comparer<T>.Default;

        T[] result = CopyToArray(items);
        QuickSortRange(result, 0, result.Length - 1, comparer);
        return result;
    }

    private static void QuickSortRange<T>(T[] a, int low, int high, IComparer<T> comparer)
    {
        if (low >= high)
            return;

        int pivotIndex = Partition(a, low, high, comparer);
        QuickSortRange(a, low, pivotIndex - 1, comparer);    // left of pivot
        QuickSortRange(a, pivotIndex + 1, high, comparer);   // right of pivot
    }

    // Lomuto partition with the MIDDLE item as pivot.
    // (Taking the middle avoids the slow worst case when the list is already sorted.)
    private static int Partition<T>(T[] a, int low, int high, IComparer<T> comparer)
    {
        int mid = low + (high - low) / 2;
        Swap(a, mid, high);           // move pivot to the end out of the way
        T pivot = a[high];

        int i = low;                  // everything before i is smaller than pivot
        for (int j = low; j < high; j++)
        {
            if (comparer.Compare(a[j], pivot) < 0)
            {
                Swap(a, i, j);
                i++;
            }
        }

        Swap(a, i, high);             // put pivot right after the smaller items
        return i;                     // pivot's final position
    }

    // ================= HELPERS =================
    private static void Swap<T>(T[] a, int x, int y)
    {
        (a[x], a[y]) = (a[y], a[x]);
    }

    private static T[] CopyToArray<T>(IReadOnlyList<T> items)
    {
        T[] copy = new T[items.Count];
        for (int i = 0; i < items.Count; i++)
            copy[i] = items[i];
        return copy;
    }
}