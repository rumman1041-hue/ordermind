using OrderMind.Core.Dtos.Areas;

namespace OrderMind.Core.Interfaces;

public interface IRouteService
{
    Task<DeliveryRouteDto> GetTodayRouteAsync(int businessId, int? startAreaId);
}
