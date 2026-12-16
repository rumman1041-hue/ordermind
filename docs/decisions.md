# Decisions log

Write here any choice that changes someone else's work (new endpoint shape, renamed field).

| Date | Decision | Who must know |
|------|----------|---------------|
| Sprint 1 | .NET SDK version for the whole team: **.NET 10** | Everyone |
| Sprint 1 | Roles are stored as text in the database: `Owner`, `Staff` | Everyone |
| Sprint 1 | JWT carries these claims: user id, name, email, role, `businessId` | Everyone |
| Sprint 1 | Every module adds its own `AddXxxModule()` extension in its own file; `Program.cs` gets one line per module | Everyone |
| Sprint 1 | Each table's EF configuration goes in `OrderMind.Infrastructure/Data/Configurations/<Entity>Configuration.cs` (picked up automatically) | Everyone |
| Sprint 2 | **Get the business from the token, never from the request:** `User.GetBusinessId()` and `User.GetUserId()` (in `OrderMind.Core.Interfaces`). Always filter every query by it | Everyone |
| Sprint 2 | **Throw `AppException`** (`AppException.NotFound("...")`, `.Conflict`, `.BadRequest`, `.Forbidden`) from services; the middleware turns it into `{ "error": "...", "details": {} }`. Do not return error objects by hand | Everyone |
| Sprint 2 | Validation: put `[Required]`, `[Range]`, `[MaxLength]`... on request DTOs; failures return 400 in the shared format automatically | Everyone (esp. Abeera, Momina) |
| Sprint 2 | 401 and 403 also use the shared error format. Staff calling an Owner-only endpoint gets 403 | Mobile (Momina) |
| Sprint 2 | Login/register response: `{ "token": "...", "user": { id, businessId, name, email, role } }` | Mobile (Momina) |
| Sprint 3 | Reports read orders through `IReportDataSource` (one adapter class), so only that file knows the Orders tables | Abeera, Mehreen |
| Sprint 4 | "Today" means the shop's local day (UTC+5, `Reports:UtcOffsetHours`), not the UTC day | Everyone |
| Sprint 4 | Cloud test server uses `Database__MigrateOnStartup=true`: each deploy applies new migrations itself | Everyone |
