using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Dtos.Areas;
using OrderMind.Core.Entities;
using OrderMind.Core.Exceptions;
using OrderMind.Core.Interfaces;
using OrderMind.Infrastructure.Data;

namespace OrderMind.Infrastructure.Areas;

public class AreaService : IAreaService
{
    private readonly AppDbContext _db;

    public AreaService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<AreaGraphDto> GetGraphAsync(int businessId)
    {
        var areas = await _db.Areas
            .Where(a => a.BusinessId == businessId)
            .OrderBy(a => a.Id)
            .ToListAsync();

        var areaIds = areas.Select(a => a.Id).ToList();
        var links = await _db.AreaLinks
            .Where(l => areaIds.Contains(l.FromAreaId))
            .OrderBy(l => l.FromAreaId).ThenBy(l => l.ToAreaId)
            .ToListAsync();

        return new AreaGraphDto
        {
            Areas = areas.Select(a => new AreaDto { Id = a.Id, Name = a.Name }).ToList(),
            Links = links.Select(ToDto).ToList()
        };
    }

    public async Task<AreaDto> CreateAreaAsync(int businessId, CreateAreaRequest request)
    {
        var name = request.Name.Trim();

        if (await _db.Areas.AnyAsync(a => a.BusinessId == businessId && a.Name == name))
        {
            throw AppException.Conflict($"The area '{name}' already exists.");
        }

        var area = new Area { BusinessId = businessId, Name = name };
        _db.Areas.Add(area);
        await _db.SaveChangesAsync();
        return new AreaDto { Id = area.Id, Name = area.Name };
    }

    public async Task<AreaLinkDto> CreateLinkAsync(int businessId, CreateAreaLinkRequest request)
    {
        var fromId = request.FromAreaId!.Value;
        var toId = request.ToAreaId!.Value;

        if (fromId == toId)
        {
            throw AppException.BadRequest("An area cannot be linked to itself.");
        }

        // Both areas must belong to THIS business.
        var found = await _db.Areas
            .Where(a => a.BusinessId == businessId && (a.Id == fromId || a.Id == toId))
            .CountAsync();
        if (found != 2)
        {
            throw AppException.NotFound("One or both areas were not found.");
        }

        // A road works both ways, so A->B and B->A are the same road.
        var exists = await _db.AreaLinks.AnyAsync(l =>
            (l.FromAreaId == fromId && l.ToAreaId == toId) ||
            (l.FromAreaId == toId && l.ToAreaId == fromId));
        if (exists)
        {
            throw AppException.Conflict("These two areas are already linked.");
        }

        var link = new AreaLink { FromAreaId = fromId, ToAreaId = toId, DistanceKm = request.DistanceKm };
        _db.AreaLinks.Add(link);
        await _db.SaveChangesAsync();
        return ToDto(link);
    }

    private static AreaLinkDto ToDto(AreaLink l) => new()
    {
        FromAreaId = l.FromAreaId,
        ToAreaId = l.ToAreaId,
        DistanceKm = l.DistanceKm
    };
}
