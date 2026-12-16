using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Dtos.Auth;
using OrderMind.Core.Entities;
using OrderMind.Core.Exceptions;
using OrderMind.Core.Interfaces;
using OrderMind.Infrastructure.Data;

namespace OrderMind.Infrastructure.Auth;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly ITokenService _tokens;

    public AuthService(AppDbContext db, ITokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var email = NormalizeEmail(request.Email);

        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            throw AppException.Conflict("An account with this email already exists.");
        }

        var business = new Business
        {
            Name = request.BusinessName.Trim(),
            Phone = request.Phone?.Trim(),
            Address = request.Address?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        var owner = new User
        {
            Business = business,
            Name = request.OwnerName.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRole.Owner
        };

        // One SaveChanges = one database transaction: either both rows are created or neither.
        _db.Users.Add(owner);
        await _db.SaveChangesAsync();

        return BuildResponse(owner);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var email = NormalizeEmail(request.Email);
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        // Same message for "no such email" and "wrong password" so nobody can probe which emails exist.
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw AppException.Unauthorized("Invalid email or password.");
        }

        return BuildResponse(user);
    }

    public async Task<UserDto> GetMeAsync(int userId)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
        {
            throw AppException.Unauthorized("This account no longer exists.");
        }
        return ToDto(user);
    }

    internal static UserDto ToDto(User user) => new()
    {
        Id = user.Id,
        BusinessId = user.BusinessId,
        Name = user.Name,
        Email = user.Email,
        Role = user.Role.ToString()
    };

    private AuthResponse BuildResponse(User user) => new()
    {
        Token = _tokens.CreateToken(user),
        User = ToDto(user)
    };

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
