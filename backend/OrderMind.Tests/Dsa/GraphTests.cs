using OrderMind.Dsa;

namespace OrderMind.Tests.Dsa;

public class GraphTests
{
    private const string Todo = "Remove Skip after you implement Graph";

    [Fact(Skip = Todo)]
    public void AddEdge_IsTwoWay_AndCreatesTheNodes()
    {
        var graph = new Graph();

        graph.AddEdge(1, 2, 5m);

        Assert.Equal(2, graph.NodeCount);
        Assert.Contains((2, 5m), graph.Neighbors(1));
        Assert.Contains((1, 5m), graph.Neighbors(2));
    }

    [Fact(Skip = Todo)]
    public void AddNode_Twice_DoesNotDuplicate()
    {
        var graph = new Graph();
        graph.AddNode(7);
        graph.AddNode(7);

        Assert.Equal(1, graph.NodeCount);
        Assert.True(graph.Contains(7));
        Assert.Empty(graph.Neighbors(7));
    }

    [Fact(Skip = Todo)]
    public void UnknownNode_HasNoNeighbours_AndIsNotContained()
    {
        var graph = new Graph();

        Assert.False(graph.Contains(99));
        Assert.Empty(graph.Neighbors(99));
    }

    [Fact(Skip = Todo)]
    public void NegativeWeight_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Graph().AddEdge(1, 2, -1m));
    }

    [Fact(Skip = Todo)]
    public void SameEdgeAddedTwice_KeepsTheSmallerWeight_AndNoDuplicateNeighbour()
    {
        var graph = new Graph();
        graph.AddEdge(1, 2, 9m);
        graph.AddEdge(2, 1, 4m);

        Assert.Single(graph.Neighbors(1));
        Assert.Equal(4m, graph.Neighbors(1)[0].Weight);
    }
}
