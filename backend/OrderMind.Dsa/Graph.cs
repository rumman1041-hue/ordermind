namespace OrderMind.Dsa;

/// <summary>
/// Rumman writes this: an undirected weighted graph stored as an adjacency list
/// (for example a Dictionary from node id to a list of (neighbour, weight)).
/// Nodes are area ids; weights are distances in km.
/// </summary>
public class Graph
{
    public int NodeCount => throw new NotImplementedException("TODO (Rumman)");

    /// <summary>Adds a node if it is not there yet (adding twice does nothing).</summary>
    public void AddNode(int node) => throw new NotImplementedException("TODO (Rumman)");

    public bool Contains(int node) => throw new NotImplementedException("TODO (Rumman)");

    /// <summary>
    /// Adds a two-way edge. Creates missing nodes. Throws ArgumentException if the weight is negative
    /// (Dijkstra does not work with negative weights). If the edge already exists, keep the smaller weight.
    /// </summary>
    public void AddEdge(int a, int b, decimal weight) => throw new NotImplementedException("TODO (Rumman)");

    /// <summary>Neighbours of a node as (node id, weight) pairs. Unknown node returns an empty list.</summary>
    public IReadOnlyList<(int To, decimal Weight)> Neighbors(int node) => throw new NotImplementedException("TODO (Rumman)");
}
