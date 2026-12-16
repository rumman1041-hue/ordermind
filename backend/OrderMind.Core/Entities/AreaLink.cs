namespace OrderMind.Core.Entities;

/// <summary>A road between two areas (an edge of the graph). Distance is in kilometres.</summary>
public class AreaLink
{
    public int FromAreaId { get; set; }
    public int ToAreaId { get; set; }
    public decimal DistanceKm { get; set; }

    public Area? FromArea { get; set; }
    public Area? ToArea { get; set; }
}
