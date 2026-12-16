using OrderMind.Dsa;

namespace OrderMind.Tests.Dsa;

public class DijkstraTests
{
    private const string Todo = "Remove Skip after you implement Dijkstra (and Graph)";

    /// <summary>
    ///   1 --4-- 2
    ///   |       |
    ///   1       1        (3 is the shortcut: 1-3-2 costs 2, not 4)
    ///   +-- 3 --+
    ///   4 is alone (no roads)
    /// </summary>
    private static Graph Sample()
    {
        var g = new Graph();
        g.AddEdge(1, 2, 4m);
        g.AddEdge(1, 3, 1m);
        g.AddEdge(3, 2, 1m);
        g.AddNode(4);
        return g;
    }

    [Fact(Skip = Todo)]
    public void FindsTheShortestDistance_NotTheDirectRoad()
    {
        var d = Dijkstra.ShortestDistances(Sample(), 1);

        Assert.Equal(0m, d[1]);
        Assert.Equal(2m, d[2]);
        Assert.Equal(1m, d[3]);
    }

    [Fact(Skip = Todo)]
    public void UnreachableNode_IsMissingFromTheResult()
    {
        var d = Dijkstra.ShortestDistances(Sample(), 1);

        Assert.False(d.ContainsKey(4));
    }

    [Fact(Skip = Todo)]
    public void UnknownSource_ReturnsEmpty()
    {
        Assert.Empty(Dijkstra.ShortestDistances(Sample(), 99));
    }

    [Fact(Skip = Todo)]
    public void SingleNodeGraph_HasOnlyTheSourceAtZero()
    {
        var g = new Graph();
        g.AddNode(5);

        var d = Dijkstra.ShortestDistances(g, 5);

        Assert.Single(d);
        Assert.Equal(0m, d[5]);
    }

    [Fact(Skip = Todo)]
    public void Distances_AreTheSameInBothDirections()
    {
        var g = Sample();

        Assert.Equal(Dijkstra.ShortestDistances(g, 1)[2], Dijkstra.ShortestDistances(g, 2)[1]);
    }

    [Fact(Skip = Todo)]
    public void ShortestPath_ReturnsTheNodesInOrder()
    {
        var result = Dijkstra.ShortestPath(Sample(), 1, 2);

        Assert.NotNull(result);
        Assert.Equal(new[] { 1, 3, 2 }, result!.Value.Path);
        Assert.Equal(2m, result.Value.Distance);
    }

    [Fact(Skip = Todo)]
    public void ShortestPath_ToUnreachableNode_ReturnsNull()
    {
        Assert.Null(Dijkstra.ShortestPath(Sample(), 1, 4));
    }

    [Fact(Skip = Todo)]
    public void ShortestPath_ToItself_IsJustThatNode()
    {
        var result = Dijkstra.ShortestPath(Sample(), 3, 3);

        Assert.Equal(new[] { 3 }, result!.Value.Path);
        Assert.Equal(0m, result.Value.Distance);
    }
}
