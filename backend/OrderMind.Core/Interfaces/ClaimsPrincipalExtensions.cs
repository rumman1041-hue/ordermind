using System.Security.Claims;
using OrderMind.Core.Exceptions;

namespace OrderMind.Core.Interfaces;

/// <summary>
/// Read the logged-in user from the JWT. Every module uses these to know WHICH business's data to touch:
/// always filter by User.GetBusinessId(), never trust a BusinessId sent by the app.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user) => ReadInt(user, ClaimTypes.NameIdentifier);

    public static int GetBusinessId(this ClaimsPrincipal user) => ReadInt(user, CustomClaimTypes.BusinessId);

    public static string GetRole(this ClaimsPrincipal user) => user.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

    private static int ReadInt(ClaimsPrincipal user, string claimType)
    {
        var value = user.FindFirst(claimType)?.Value;
        if (!int.TryParse(value, out var id))
        {
            throw AppException.Unauthorized("Invalid token.");
        }
        return id;
    }
}
