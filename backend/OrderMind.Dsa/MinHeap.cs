namespace OrderMind.Dsa;

/// <summary>
/// Rumman writes this: a binary min-heap stored in an array (NOT a wrapper around PriorityQueue or SortedSet).
/// The item the comparer says is SMALLEST is always on top.
///
/// Idea (in words): the parent of index i is (i-1)/2, its children are 2i+1 and 2i+2.
/// Push: add at the end, then "sift up" while smaller than the parent.
/// Pop: take the root, move the last item to the root, then "sift down" by swapping with the smaller child.
/// </summary>
public class MinHeap<T>
{
    public MinHeap(IComparer<T> comparer)
    {
        throw new NotImplementedException("TODO (Rumman)");
    }

    public int Count => throw new NotImplementedException("TODO (Rumman)");

    /// <summary>Adds an item.</summary>
    public void Push(T item) => throw new NotImplementedException("TODO (Rumman)");

    /// <summary>Returns the smallest item without removing it. Throws InvalidOperationException when empty.</summary>
    public T Peek() => throw new NotImplementedException("TODO (Rumman)");

    /// <summary>Removes and returns the smallest item. Throws InvalidOperationException when empty.</summary>
    public T Pop() => throw new NotImplementedException("TODO (Rumman)");
}
