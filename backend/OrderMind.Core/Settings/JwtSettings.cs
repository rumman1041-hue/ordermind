namespace OrderMind.Core.Settings;

/// <summary>
/// Bound from the "Jwt" section of configuration.
/// Issuer, Audience and ExpiryMinutes live in appsettings.json.
/// Key is a secret: it lives in user-secrets locally and in environment settings on the server.
/// </summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 60;
}
