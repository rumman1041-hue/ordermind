namespace OrderMind.Core.Interfaces;

/// <summary>Names of the custom claims inside our JWT. Other modules read BusinessId from here.</summary>
public static class CustomClaimTypes
{
    public const string BusinessId = "businessId";
}
