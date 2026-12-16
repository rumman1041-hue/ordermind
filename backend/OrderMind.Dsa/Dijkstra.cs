namespace OrderMind.Dsa;

/// <summary>Rumman writes this. Used by RouteService to find the nearest next delivery stop.</summary>
public static class Dijkstra
{
    /// <summary>
    /// Shortest road distance from <paramref name="source"/> to every node you can reach.
    /// The result contains only reachable nodes (the source itself is there with distance 0);
    /// unreachable nodes are simply missing. If the source is not in the graph, return an empty dictionary.
    ///
    /// Idea (in words): distance[source] = 0, all others unknown (infinity). Repeatedly take the not-yet-finished
    /// node with the smallest known distance (use a priority queue / your MinHeap), then for each neighbour check
    /// whether going through this node is shorter than what we know, and update it. Stop when nothing is left.
    /// </summary>
    public static Dictionary<int, decimal> ShortestDistances(Graph graph, int source)
    {
        throw new NotImplementedException("TODO (Rumman): write Dijkstra yourself.");
    }

    /// <summary>
    /// The list of node ids from <paramref name="from"/> to <paramref name="to"/> (both included) and the total distance,
    /// or null if there is no path. Keep the previous node of each node while running Dijkstra,
    /// then walk back from "to" and reverse. Good for the report and the viva; the app screen does not need it yet.
    /// </summary>
    public static (List<int> Path, decimal Distance)? ShortestPath(Graph graph, int from, int to)
    {
        throw new NotImplementedException("TODO (Rumman)");
    }
}
