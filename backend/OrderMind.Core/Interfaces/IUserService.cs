using OrderMind.Core.Dtos;
using OrderMind.Core.Dtos.Auth;
using OrderMind.Core.Dtos.Users;

namespace OrderMind.Core.Interfaces;

public interface IUserService
{
    Task<PagedResult<UserDto>> ListAsync(int businessId);
    Task<UserDto> CreateStaffAsync(int businessId, CreateStaffRequest request);
    Task DeleteAsync(int businessId, int currentUserId, int userId);
}
