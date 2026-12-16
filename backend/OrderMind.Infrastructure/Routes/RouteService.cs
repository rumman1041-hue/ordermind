using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OrderMind.Core.Dtos.Areas;
using OrderMind.Core.Exceptions;
using OrderMind.Core.Interfaces;
using OrderMind.Core.Settings;
using OrderMind.Dsa;
using OrderMind.Infrastructure.Data;

namespace OrderMind.Infrastructure.Routes;

/// <summary>
/// Builds today's delivery route: start at one area (the depot), then always drive to the nearest
/// area that still has shipped orders. "Nearest" is the shortest road distance from YOUR Dijkstra.
/// </summary>
public class RouteService : IRouteService
{
    private readonly AppDbContext _db;
    private readonly IRouteDataSource _routeData;
    private readonly TimeProvider _time;
    private readonly ReportSettings _settings;

    public RouteService(AppDbContext db, IRouteDataSource routeData, TimeProvider time, IOptions<ReportSettings> settings)
    {
        _db = db;
        _routeData = routeData;
        _time = time;
        _settings = settings.Value;
    }

    public async Task<DeliveryRouteDto> GetTodayRouteAsync(int businessId, int? startAreaId)
    {
        var areas = await _db.Areas.Where(a => a.BusinessId == businessId).OrderBy(a => a.Id).ToListAsync();
        if (areas.Count == 0)
        {
            throw AppException.BadRequest("Add delivery areas first.");
        }

        var start = startAreaId == null ? areas[0] : areas.FirstOrDefault(a => a.Id == startAreaId);
        if (start == null)
        {
            throw AppException.NotFound("Start area not found.");
        }

        // Build the graph: every area is a node, every link a two-way road.
        var areaIds = areas.Select(a => a.Id).ToList();
        var links = await _db.AreaLinks.Where(l => areaIds.Contains(l.FromAreaId)).ToListAsync();
        var graph = new Graph();
        foreach (var area in areas)
        {
            graph.AddNode(area.Id);
        }
        foreach (var link in links)
        {
            graph.AddEdge(link.FromAreaId, link.ToAreaId, link.DistanceKm);
        }

        // Today's shipped orders per area (local day -> UTC range).
        var todayLocal = _time.GetUtcNow().UtcDateTime.AddHours(_settings.UtcOffsetHours).Date;
        var fromUtc = DateTime.SpecifyKind(todayLocal.AddHours(-_settings.UtcOffsetHours), DateTimeKind.Utc);
        var shipped = await _routeData.GetShippedOrdersByAreaAsync(businessId, fromUtc, fromUtc.AddDays(1));
        var remaining = shipped.Where(kv => areaIds.Contains(kv.Key)).ToDictionary(kv => kv.Key, kv => kv.Value);

        var names = areas.ToDictionary(a => a.Id, a => a.Name);
        var route = new DeliveryRouteDto { StartAreaId = start.Id, StartAreaName = start.Name };
        var current = start.Id;

        // If the depot itself has orders, those are the first stop (0 km).
        if (remaining.Remove(start.Id, out var depotOrders))
        {
            AddStop(route, start.Id, names[start.Id], 0m, depotOrders);
        }

        while (remaining.Count > 0)
        {
            var distances = Dijkstra.ShortestDistances(graph, current);
            var reachable = remaining.Keys.Where(distances.ContainsKey).ToList();
            if (reachable.Count == 0)
            {
                break; // everything left is cut off from the road network
            }

            var next = reachable.OrderBy(id => distances[id]).ThenBy(id => id).First();
            AddStop(route, next, names[next], distances[next], remaining[next]);
            remaining.Remove(next);
            current = next;
        }

        route.UnreachableAreas = remaining.Keys.OrderBy(id => id).Select(id => names[id]).ToList();
        route.TotalDistanceKm = route.Stops.Sum(s => s.DistanceFromPreviousKm);
        return route;
    }

    private static void AddStop(DeliveryRouteDto route, int areaId, string name, decimal km, int orderCount)
    {
        route.Stops.Add(new RouteStopDto
        {
            Order = route.Stops.Count + 1,
            AreaId = areaId,
            AreaName = name,
            DistanceFromPreviousKm = km,
            OrderCount = orderCount
        });
    }
}
