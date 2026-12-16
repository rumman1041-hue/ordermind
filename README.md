# OrderMind AI

Order management mobile app for small wholesalers in Pakistan.
React Native (Expo) app + ASP.NET Core Web API (.NET 10) + SQL Server.

```
backend/
  OrderMind.Api             controllers, Program.cs, Swagger
  OrderMind.Core            entities, DTOs, service interfaces
  OrderMind.Infrastructure  DbContext, migrations, seed data, token service (later: LLM client, PDF)
  OrderMind.Dsa             hand-written data structures
  OrderMind.Tests           xUnit tests
mobile/                     Expo React Native app
docs/                       API contract, decisions, report material
```

## First-time setup (backend)

You need: Git, **.NET 10 SDK**, SQL Server Express or LocalDB (Mac: SQL Server in Docker), VS Code or Visual Studio.

1. Clone and build:
   ```bash
   git clone https://github.com/<owner>/ordermind-ai.git
   cd ordermind-ai/backend
   dotnet build
   ```
2. Install the EF tool once: `dotnet tool install --global dotnet-ef --version 10.*`
3. Set your own secrets (they never go in Git). Run inside `backend/OrderMind.Api`:
   ```bash
   dotnet user-secrets set "ConnectionStrings:Default" "Server=(localdb)\\MSSQLLocalDB;Database=OrderMind;Trusted_Connection=True;TrustServerCertificate=True"
   dotnet user-secrets set "Jwt:Key" "<any random text, at least 32 characters>"
   ```
   (SQL Server Express instead of LocalDB: `Server=localhost\\SQLEXPRESS;Database=OrderMind;Trusted_Connection=True;TrustServerCertificate=True`.
   Docker on Mac: `Server=localhost,1433;Database=OrderMind;User Id=sa;Password=<yours>;TrustServerCertificate=True`.)
4. Create the database from the shared migrations (run in `backend/`):
   ```bash
   dotnet ef database update --project OrderMind.Infrastructure --startup-project OrderMind.Api
   ```
5. Run the API (reachable from your phone on the same Wi-Fi):
   ```bash
   dotnet run --project OrderMind.Api
   ```
   Open http://localhost:5000/swagger. On first run in Development the demo data is seeded.
6. Run the tests: `dotnet test`

### Demo accounts (Development only)

| Role  | Email                  | Password     |
|-------|------------------------|--------------|
| Owner | owner@ordermind.test   | Demo@12345   |
| Staff | staff@ordermind.test   | Demo@12345   |

### Trying the API in Swagger

1. `POST /api/auth/login` with `{"email": "owner@ordermind.test", "password": "Demo@12345"}` -> copy the `token`.
   (Or `POST /api/auth/register` to create your own business.)
2. Click **Authorize**, paste the token, Authorize.
3. `GET /api/auth/me` returns the user. `GET /api/users` works for the Owner and gives 403 for the Staff token.
4. Staff login: `staff@ordermind.test` / `Demo@12345`.

### Endpoints (Rumman)

| Endpoint | Who |
|----------|-----|
| `POST /api/auth/register`, `POST /api/auth/login` | anyone |
| `GET /api/auth/me` | logged in |
| `GET /api/users`, `POST /api/users`, `DELETE /api/users/{id}` | Owner |
| `GET /api/reports/summary`, `/daily-sales?days=30`, `/top-products?limit=5` | Owner |
| `GET /api/areas`, `POST /api/areas`, `POST /api/areas/links` | read: logged in, write: Owner |
| `GET /api/routes/today?startAreaId=` | logged in |

Every error looks like `{ "error": "message", "details": {} }`.

## Adding your own tables (Mehreen, Abeera, Momina)

1. Put your entities in `OrderMind.Core/Entities`.
2. Add `DbSet<>` lines under your name in `AppDbContext.cs` and a `Configurations/<Entity>Configuration.cs`.
3. Announce "adding migration" in the group chat. Pull `develop` first. Only one migration PR open at a time:
   ```bash
   dotnet ef migrations add <YourMigrationName> --project OrderMind.Infrastructure --startup-project OrderMind.Api
   ```
4. Register services in your own `AddXxxModule()` file and add one line to `Program.cs`.

## Branches

`main` = always demo-ready, `develop` = integration, `feature/<name>-<task>` = your work. Pull requests only, 1 approval. See `docs/decisions.md` for team decisions.
