namespace OrderMind.Dsa;

public sealed class Trie
{
    private sealed class TrieNode
    {
        public Dictionary<char, TrieNode> Children { get; } = new();
        public bool IsEndOfWord { get; set; }
    }

    private readonly TrieNode _root = new();

    public void Insert(string word)
    {
        if (string.IsNullOrWhiteSpace(word))
        {
            return;
        }

        var current = _root;
        foreach (var ch in word.Trim().ToLowerInvariant())
        {
            if (!current.Children.TryGetValue(ch, out var next))
            {
                next = new TrieNode();
                current.Children[ch] = next;
            }

            current = next;
        }

        current.IsEndOfWord = true;
    }

    public bool StartsWith(string prefix)
    {
        return FindNode(prefix) is not null;
    }

    public bool Contains(string word)
    {
        var node = FindNode(word);
        return node is { IsEndOfWord: true };
    }

    public IReadOnlyList<string> SearchPrefix(string prefix, int maxResults = 10)
    {
        var results = new List<string>();
        if (string.IsNullOrWhiteSpace(prefix) || maxResults <= 0)
        {
            return results;
        }

        var normalizedPrefix = prefix.Trim().ToLowerInvariant();
        var startNode = FindNode(normalizedPrefix);
        if (startNode is null)
        {
            return results;
        }

        var buffer = new List<char>(normalizedPrefix);
        Dfs(startNode, buffer, results, maxResults);
        return results;
    }

    private TrieNode? FindNode(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var current = _root;
        foreach (var ch in text.Trim().ToLowerInvariant())
        {
            if (!current.Children.TryGetValue(ch, out var next))
            {
                return null;
            }

            current = next;
        }

        return current;
    }

    private static void Dfs(TrieNode node, List<char> buffer, List<string> results, int maxResults)
    {
        if (results.Count >= maxResults)
        {
            return;
        }

        if (node.IsEndOfWord)
        {
            results.Add(new string(buffer.ToArray()));
        }

        foreach (var pair in node.Children.OrderBy(p => p.Key))
        {
            if (results.Count >= maxResults)
            {
                break;
            }

            buffer.Add(pair.Key);
            Dfs(pair.Value, buffer, results, maxResults);
            buffer.RemoveAt(buffer.Count - 1);
        }
    }
}