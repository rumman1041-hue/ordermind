namespace OrderMind.Core.Entities;

/// <summary>A delivery area. These are the nodes of the graph used by Dijkstra in Sprint 4.</summary>
public class Area
{
    public int Id { get; set; }
    public int BusinessId { get; set; }
    public string Name { get; set; } = string.Empty;

    public Business? Business { get; set; }
}
