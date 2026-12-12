// File: backend/OrderMind.Dsa/HashTable.cs
// Owner: Mehreen
// A hash table written by hand (no Dictionary, no List inside).
// Collisions are handled by SEPARATE CHAINING: every bucket is a small linked list.

namespace OrderMind.Dsa;

public class HashTable<TKey, TValue> where TKey : notnull
{
    // ---------- 1. The building block: one node of a linked list ----------
    // Each node holds one key-value pair and points to the next node in the same bucket.
    private sealed class Node
    {
        public TKey Key { get; }
        public TValue Value { get; set; }
        public Node? Next { get; set; }

        public Node(TKey key, TValue value, Node? next)
        {
            Key = key;
            Value = value;
            Next = next;
        }
    }

    // ---------- 2. The data the table keeps ----------
    // When Count / number of buckets goes above this, the table grows.
    private const double MaxLoadFactor = 0.75;

    // The "drawers". Each slot is the first node of a linked list, or null if empty.
    private Node?[] _buckets;

    // How many key-value pairs are stored.
    public int Count { get; private set; }

    // How many buckets there are right now (useful in tests to see a resize happen).
    public int Capacity => _buckets.Length;

    // ---------- 3. Constructor ----------
    public HashTable(int capacity = 8)
    {
        if (capacity < 1)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1.");

        _buckets = new Node?[capacity];
    }

    // ---------- 4. Pick a bucket for a key ----------
    // GetHashCode() turns the key into a number. It can be negative, so "& 0x7FFFFFFF"
    // clears the sign bit to make it positive. "% length" keeps it between 0 and length-1.
    private static int GetIndex(TKey key, int length)
    {
        return (key.GetHashCode() & 0x7FFFFFFF) % length;
    }

    // Two keys are "the same" if Equals says so (for strings: same text, same case).
    private static bool KeysEqual(TKey a, TKey b)
    {
        return EqualityComparer<TKey>.Default.Equals(a, b);
    }

    // ---------- 5. Add (or update) ----------
    public void Add(TKey key, TValue value)
    {
        if (key is null)
            throw new ArgumentNullException(nameof(key));

        int index = GetIndex(key, _buckets.Length);

        // Walk the chain. If the key is already there, just replace the value.
        for (Node? current = _buckets[index]; current != null; current = current.Next)
        {
            if (KeysEqual(current.Key, key))
            {
                current.Value = value;
                return;               // Count does not change
            }
        }

        // Key is new: put a new node at the FRONT of the chain (fastest, no walking).
        _buckets[index] = new Node(key, value, _buckets[index]);
        Count++;

        // Too full? Grow so chains stay short and lookups stay fast.
        if ((double)Count / _buckets.Length > MaxLoadFactor)
            Resize();
    }

    // ---------- 6. TryGet: find without throwing ----------
    public bool TryGet(TKey key, out TValue value)
    {
        if (key is null)
            throw new ArgumentNullException(nameof(key));

        int index = GetIndex(key, _buckets.Length);

        for (Node? current = _buckets[index]; current != null; current = current.Next)
        {
            if (KeysEqual(current.Key, key))
            {
                value = current.Value;
                return true;
            }
        }

        value = default!;             // "!" tells the compiler we know it may be empty
        return false;
    }

    // ---------- 7. Get: find, or throw if missing ----------
    public TValue Get(TKey key)
    {
        if (TryGet(key, out TValue value))
            return value;

        throw new KeyNotFoundException($"Key '{key}' was not found.");
    }

    // ---------- 8. Contains ----------
    public bool Contains(TKey key)
    {
        return TryGet(key, out _);   // "_" means we do not need the value
    }

    // ---------- 9. Remove ----------
    public bool Remove(TKey key)
    {
        if (key is null)
            throw new ArgumentNullException(nameof(key));

        int index = GetIndex(key, _buckets.Length);
        Node? previous = null;
        Node? current = _buckets[index];

        while (current != null)
        {
            if (KeysEqual(current.Key, key))
            {
                if (previous == null)
                    _buckets[index] = current.Next;   // removing the first node
                else
                    previous.Next = current.Next;     // skip over the node

                Count--;
                return true;
            }

            previous = current;
            current = current.Next;
        }

        return false;                 // key was not there
    }

    // ---------- 10. Resize: double the buckets and re-place every node ----------
    // Every key must get a NEW index, because the index depends on the array length.
    private void Resize()
    {
        Node?[] newBuckets = new Node?[_buckets.Length * 2];

        for (int i = 0; i < _buckets.Length; i++)
        {
            Node? current = _buckets[i];

            while (current != null)
            {
                Node? next = current.Next;                         // remember the rest of the old chain
                int newIndex = GetIndex(current.Key, newBuckets.Length);

                current.Next = newBuckets[newIndex];               // move node to front of new chain
                newBuckets[newIndex] = current;

                current = next;
            }
        }

        _buckets = newBuckets;
    }
}