using OrderMind.Core.Dtos.Auth;

namespace OrderMind.Core.Interfaces;

public interface IAuthService
{
    /// <summary>Creates a Business and its Owner account, and returns a token.</summary>
    Task<AuthResponse> RegisterAsync(RegisterRequest request);

    Task<AuthResponse> LoginAsync(LoginRequest request);

    Task<UserDto> GetMeAsync(int userId);
}
