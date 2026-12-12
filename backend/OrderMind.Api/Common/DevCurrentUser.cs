// File: backend/OrderMind.Api/Common/DevCurrentUser.cs
// Owner: Mehreen (TEMPORARY stand-in for login)
// Until JWT login exists, every request belongs to business 1
// (or the number in appsettings.Development.json under "Dev": { "BusinessId": 2 }).
// When login is added, replace this class with one that reads BusinessId from the token.

using OrderMind.Core.Common;

namespace OrderMind.Api.Common;

public class DevCurrentUser : ICurrentUser
{
    private readonly IConfiguration _config;

    public DevCurrentUser(IConfiguration config)
    {
        _config = config;
    }

    public int BusinessId => _config.GetValue<int?>("Dev:BusinessId") ?? 1;
}
