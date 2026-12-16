using OrderMind.Core.Entities;

namespace OrderMind.Core.Interfaces;

public interface ITokenService
{
    /// <summary>Creates a signed JWT carrying the user's id, name, email, role and BusinessId.</summary>
    string CreateToken(User user);
}
