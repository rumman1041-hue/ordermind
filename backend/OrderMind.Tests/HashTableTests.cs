// File: backend/OrderMind.Tests/HashTableTests.cs
// Owner: Mehreen
// Run with:  dotnet test   (from E:\OrderMind\backend)

using OrderMind.Dsa;
using Xunit;

namespace OrderMind.Tests;

public class HashTableTests
{
    // A key whose hash code is ALWAYS 42, so every key lands in the same bucket.
    // This forces collisions so we can test the linked-list chains.
    private sealed record CollidingKey(string Name)
    {
        public override int GetHashCode() => 42;
    }

    [Fact]
    public void NewTable_IsEmpty()
    {
        var table = new HashTable<string, int>();

        Assert.Equal(0, table.Count);
        Assert.False(table.Contains("cheeni"));
    }

    [Fact]
    public void Add_ThenGet_ReturnsValue()
    {
        var table = new HashTable<string, int>();

        table.Add("cheeni", 1);
        table.Add("atta", 2);

        Assert.Equal(1, table.Get("cheeni"));
        Assert.Equal(2, table.Get("atta"));
        Assert.Equal(2, table.Count);
    }

    [Fact]
    public void Add_SameKeyTwice_UpdatesValue_AndCountStaysSame()
    {
        var table = new HashTable<string, int>();

        table.Add("ghee", 3);
        table.Add("ghee", 30);

        Assert.Equal(30, table.Get("ghee"));
        Assert.Equal(1, table.Count);
    }

    [Fact]
    public void Get_MissingKey_ThrowsKeyNotFound()
    {
        var table = new HashTable<string, int>();

        Assert.Throws<KeyNotFoundException>(() => table.Get("daal"));
    }

    [Fact]
    public void TryGet_MissingKey_ReturnsFalse()
    {
        var table = new HashTable<string, int>();
        table.Add("chawal", 4);

        bool found = table.TryGet("daal", out int value);

        Assert.False(found);
        Assert.Equal(0, value);
    }

    [Fact]
    public void Remove_ExistingKey_RemovesIt()
    {
        var table = new HashTable<string, int>();
        table.Add("cheeni", 1);

        bool removed = table.Remove("cheeni");

        Assert.True(removed);
        Assert.False(table.Contains("cheeni"));
        Assert.Equal(0, table.Count);
    }

    [Fact]
    public void Remove_MissingKey_ReturnsFalse()
    {
        var table = new HashTable<string, int>();
        table.Add("cheeni", 1);

        Assert.False(table.Remove("daal"));
        Assert.Equal(1, table.Count);
    }

    [Fact]
    public void Collisions_AllKeysInOneBucket_StillWork()
    {
        var table = new HashTable<CollidingKey, int>(capacity: 100); // big, so no resize
        var a = new CollidingKey("a");
        var b = new CollidingKey("b");
        var c = new CollidingKey("c");

        table.Add(a, 1);
        table.Add(b, 2);
        table.Add(c, 3);

        // All three share bucket 42 % 100 = 42, but each is still found.
        Assert.Equal(1, table.Get(a));
        Assert.Equal(2, table.Get(b));
        Assert.Equal(3, table.Get(c));

        // Remove the middle of the chain, then the head; the rest must survive.
        Assert.True(table.Remove(b));
        Assert.True(table.Remove(c));
        Assert.Equal(1, table.Get(a));
        Assert.False(table.Contains(b));
        Assert.Equal(1, table.Count);
    }

    [Fact]
    public void Resize_KeepsEveryItem()
    {
        var table = new HashTable<string, int>(capacity: 2);

        for (int i = 0; i < 100; i++)
            table.Add("item" + i, i);

        Assert.True(table.Capacity > 2);          // it grew
        Assert.Equal(100, table.Count);
        for (int i = 0; i < 100; i++)
            Assert.Equal(i, table.Get("item" + i)); // nothing lost
    }

    [Fact]
    public void Resize_HappensAfterLoadFactor075()
    {
        var table = new HashTable<string, int>(capacity: 4);

        table.Add("a", 1);
        table.Add("b", 2);
        table.Add("c", 3);                 // 3 / 4 = 0.75, not above, so no resize
        Assert.Equal(4, table.Capacity);

        table.Add("d", 4);                 // 4 / 4 = 1.0, above 0.75, so resize
        Assert.Equal(8, table.Capacity);
    }

    [Fact]
    public void NullKey_Throws()
    {
        var table = new HashTable<string, int>();

        Assert.Throws<ArgumentNullException>(() => table.Add(null!, 1));
    }

    [Fact]
    public void Constructor_ZeroCapacity_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new HashTable<string, int>(0));
    }
}