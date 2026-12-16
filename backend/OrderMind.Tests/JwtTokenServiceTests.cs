using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using OrderMind.Core.Entities;
using OrderMind.Core.Interfaces;
using OrderMind.Core.Settings;
using OrderMind.Infrastructure.Auth;

namespace OrderMind.Tests;

public class JwtTokenServiceTests
{
    private static JwtTokenService CreateService() =>
        new(Options.Create(new JwtSettings
        {
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            Key = "this-is-a-test-key-with-at-least-32-chars!!",
            ExpiryMinutes = 30
        }));

    private static User CreateUser(UserRole role) => new()
    {
        Id = 7,
        BusinessId = 3,
        Name = "Test User",
        Email = "test@example.com",
        Role = role
    };

    [Fact]
    public void CreateToken_ContainsUserIdRoleAndBusinessId()
    {
        var token = CreateService().CreateToken(CreateUser(UserRole.Owner));
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal("7", jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.NameId || c.Type == ClaimTypes.NameIdentifier).Value);
        Assert.Equal("Owner", jwt.Claims.First(c => c.Type == "role" || c.Type == ClaimTypes.Role).Value);
        Assert.Equal("3", jwt.Claims.First(c => c.Type == CustomClaimTypes.BusinessId).Value);
    }

    [Fact]
    public void CreateToken_UsesConfiguredIssuerAudienceAndExpiry()
    {
        var token = CreateService().CreateToken(CreateUser(UserRole.Staff));
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal("TestIssuer", jwt.Issuer);
        Assert.Contains("TestAudience", jwt.Audiences);
        Assert.True(jwt.ValidTo > DateTime.UtcNow.AddMinutes(25));
        Assert.True(jwt.ValidTo < DateTime.UtcNow.AddMinutes(35));
    }
}
