using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Dtos;
using OrderMind.Core.Dtos.Auth;
using OrderMind.Core.Dtos.Users;
using OrderMind.Core.Entities;
using OrderMind.Core.Exceptions;
using OrderMind.Core.Interfaces;
using OrderMind.Infrastructure.Auth;
using OrderMind.Infrastructure.Data;

namespace OrderMind.Infrastructure.Users;

public class UserService : IUserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<UserDto>> ListAsync(int businessId)
    {
        var users = await _db.Users
            .Where(u => u.BusinessId == businessId)
            .OrderBy(u => u.Role)
            .ThenBy(u => u.Name)
            .ToListAsync();

        return new PagedResult<UserDto>
        {
            Items = users.Select(AuthService.ToDto).ToList(),
            Total = users.Count,
            Page = 1
        };
    }

    public async Task<UserDto> CreateStaffAsync(int businessId, CreateStaffRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            throw AppException.Conflict("An account with this email already exists.");
        }

        var staff = new User
        {
            BusinessId = businessId,
            Name = request.Name.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRole.Staff // an owner can only create Staff, never another Owner
        };

        _db.Users.Add(staff);
        await _db.SaveChangesAsync();
        return AuthService.ToDto(staff);
    }

    public async Task DeleteAsync(int businessId, int currentUserId, int userId)
    {
        // Filtering by BusinessId means an owner can never see or delete another shop's users (they just get 404).
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId && u.BusinessId == businessId);
        if (user == null)
        {
            throw AppException.NotFound("User not found.");
        }

        if (user.Id == currentUserId)
        {
            throw AppException.BadRequest("You cannot delete your own account.");
        }

        if (user.Role == UserRole.Owner)
        {
            throw AppException.Forbidden("Owner accounts cannot be deleted.");
        }

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
    }
}
