using OrderMind.Core.Dtos;
using OrderMind.Core.Dtos.Areas;

namespace OrderMind.Core.Interfaces;

public interface IAreaService
{
    Task<AreaGraphDto> GetGraphAsync(int businessId);
    Task<AreaDto> CreateAreaAsync(int businessId, CreateAreaRequest request);
    Task<AreaLinkDto> CreateLinkAsync(int businessId, CreateAreaLinkRequest request);
}
