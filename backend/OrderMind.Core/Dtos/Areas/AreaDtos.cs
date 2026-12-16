using System.ComponentModel.DataAnnotations;

namespace OrderMind.Core.Dtos.Areas;

public class CreateAreaRequest
{
    [Required, MaxLength(150)] public string Name { get; set; } = string.Empty;
}

public class CreateAreaLinkRequest
{
    [Required] public int? FromAreaId { get; set; }
    [Required] public int? ToAreaId { get; set; }
    [Range(0.01, 100000)] public decimal DistanceKm { get; set; }
}

public class AreaDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class AreaLinkDto
{
    public int FromAreaId { get; set; }
    public int ToAreaId { get; set; }
    public decimal DistanceKm { get; set; }
}

public class AreaGraphDto
{
    public List<AreaDto> Areas { get; set; } = new();
    public List<AreaLinkDto> Links { get; set; } = new();
}

public class RouteStopDto
{
    public int Order { get; set; }
    public int AreaId { get; set; }
    public string AreaName { get; set; } = string.Empty;
    public decimal DistanceFromPreviousKm { get; set; }
    public int OrderCount { get; set; }
}

public class DeliveryRouteDto
{
    public int StartAreaId { get; set; }
    public string StartAreaName { get; set; } = string.Empty;
    public List<RouteStopDto> Stops { get; set; } = new();
    public decimal TotalDistanceKm { get; set; }
    /// <summary>Areas that have shipped orders today but cannot be reached from the start area (no road links).</summary>
    public List<string> UnreachableAreas { get; set; } = new();
}
