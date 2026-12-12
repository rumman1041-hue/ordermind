// File: backend/OrderMind.Core/Common/ICurrentUser.cs
// Owner: Mehreen (stand-in until login/JWT exists)
// Tells services WHICH business the current request belongs to.
// Services only depend on this interface, so when real login (JWT) is added,
// only the class behind it changes. ProductService does not change at all.

namespace OrderMind.Core.Common;

public interface ICurrentUser
{
    int BusinessId { get; }
}
