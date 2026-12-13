// File: backend/OrderMind.Dsa/MinHeap.cs
// Owner: Mehreen
// A hand-written binary MIN-heap stored in an array (no List, no PriorityQueue).
// The SMALLEST item (by the comparer) is always at the top, ready to take out.
//
// How a tree fits in an array:
//            [0]                 parent of i      = (i - 1) / 2
//          /     \               left child of i  = 2 * i + 1
//        [1]     [2]             right child of i = 2 * i + 2
//       /  \     /  \
//     [3] [4]  [5]  [6]
//
// Heap rule: every parent is <= both of its children. Nothing else is ordered.

namespace OrderMind.Dsa;

public class MinHeap<T>
{
    private T[] _items;
    private readonly IComparer<T> _comparer;

    public int Count { get; private set; }
    public bool IsEmpty => Count == 0;

    // Empty heap. The comparer decides what "smallest" means (null = default order).
    public MinHeap(IComparer<T>? comparer = null, int capacity = 8)
    {
        if (capacity < 1)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1.");

        _comparer = comparer ?? Comparer<T>.Default;
        _items = new T[capacity];
    }

    // Build a heap from many items at once in O(n) ("heapify").
    // Faster than inserting them one by one, which is O(n log n).
    public MinHeap(IReadOnlyList<T> items, IComparer<T>? comparer = null)
    {
        if (items is null) throw new ArgumentNullException(nameof(items));

        _comparer = comparer ?? Comparer<T>.Default;
        _items = new T[Math.Max(8, items.Count)];
        for (int i = 0; i < items.Count; i++)
            _items[i] = items[i];
        Count = items.Count;

        // Leaves (the second half) are already tiny heaps. Fix every parent from the
        // last one up to the root by pushing it down.
        for (int i = Count / 2 - 1; i >= 0; i--)
            SiftDown(i);
    }

    // ---------- Insert: O(log n) ----------
    // Put the new item at the end, then let it "bubble up" while it is smaller than its parent.
    public void Insert(T item)
    {
        if (Count == _items.Length)
            Grow();

        _items[Count] = item;
        Count++;
        SiftUp(Count - 1);
    }

    // ---------- Peek: O(1) ----------
    // Look at the smallest item without removing it.
    public T Peek()
    {
        if (Count == 0)
            throw new InvalidOperationException("The heap is empty.");
        return _items[0];
    }

    // ---------- ExtractMin: O(log n) ----------
    // Take the top. Move the LAST item to the top, then let it "sink down"
    // while it is bigger than its smaller child.
    public T ExtractMin()
    {
        if (Count == 0)
            throw new InvalidOperationException("The heap is empty.");

        T min = _items[0];
        Count--;

        if (Count > 0)
        {
            _items[0] = _items[Count];
            SiftDown(0);
        }

        _items[Count] = default!;   // clear the old slot so the object can be freed
        return min;
    }

    public bool TryExtractMin(out T item)
    {
        if (Count == 0)
        {
            item = default!;
            return false;
        }

        item = ExtractMin();
        return true;
    }

    // ---------- helpers ----------

    private void SiftUp(int i)
    {
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (!IsLess(i, parent))
                break;                // parent is smaller or equal: heap rule holds

            Swap(i, parent);
            i = parent;
        }
    }

    private void SiftDown(int i)
    {
        while (true)
        {
            int left = 2 * i + 1;
            int right = left + 1;
            int smallest = i;

            if (left < Count && IsLess(left, smallest))
                smallest = left;
            if (right < Count && IsLess(right, smallest))
                smallest = right;

            if (smallest == i)
                break;                // both children are bigger or equal: heap rule holds

            Swap(i, smallest);
            i = smallest;
        }
    }

    private bool IsLess(int a, int b) => _comparer.Compare(_items[a], _items[b]) < 0;

    private void Swap(int a, int b) => (_items[a], _items[b]) = (_items[b], _items[a]);

    private void Grow()
    {
        T[] bigger = new T[_items.Length * 2];
        for (int i = 0; i < Count; i++)
            bigger[i] = _items[i];
        _items = bigger;
    }
}
