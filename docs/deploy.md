# Cloud test server (Sprint 4): Azure App Service + Azure SQL

Goal: everyone can point the app at one shared URL. `develop` is deployed after every merge.

## 1. Create the resources (Azure Portal, student subscription)
1. **Resource group**: `ordermind-rg`.
2. **Azure SQL Database** (Basic/serverless free tier): create a SQL server (note the admin login and password), a database `OrderMind`.
   - Networking: tick **Allow Azure services and resources to access this server**.
   - Add your own laptop IP too, if you want to look at the data from SSMS.
3. **App Service**: Publish = Code, Runtime stack = **.NET 10**, OS = Linux, plan = Free F1 or Basic B1. Name it e.g. `ordermind-api`.

## 2. Settings (App Service -> Settings -> Environment variables). Secrets live ONLY here, never in Git.

| Name | Value |
|------|-------|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__Default` | `Server=tcp:<server>.database.windows.net,1433;Database=OrderMind;User ID=<admin>;Password=<password>;Encrypt=True;TrustServerCertificate=False;` |
| `Jwt__Key` | a long random text (32+ characters), different from your laptop's |
| `Database__MigrateOnStartup` | `true` (creates/updates the tables when the app starts) |

(Two underscores `__` stand for `:` in the setting names.)

## 3. Automatic deploy of `develop`
1. App Service -> Overview -> **Download publish profile**.
2. GitHub repo -> Settings -> Secrets and variables -> Actions:
   - **Secret** `AZURE_WEBAPP_PUBLISH_PROFILE` = the whole content of the downloaded file.
   - **Variable** `AZURE_WEBAPP_NAME` = `ordermind-api`.
3. Merge anything into `develop` (or Actions -> Deploy develop -> Run workflow). 

## 4. Check it
- `https://<app-name>.azurewebsites.net/swagger` opens.
- `POST /api/auth/register` creates a business (the demo seed data is only for laptops, not the server).
- In the mobile app set `EXPO_PUBLIC_API_URL=https://<app-name>.azurewebsites.net` in `.env`.
- The first request after a pause can take ~30 seconds on the free plan (cold start).

## Problems
| Problem | Fix |
|---------|-----|
| 500 on every request | Look at App Service -> Log stream. Usually `ConnectionStrings__Default` or `Jwt__Key` is missing |
| `Cannot open server ... firewall` | Azure SQL -> Networking -> allow Azure services |
| Works locally, 401 in the cloud | `Jwt__Key` must be set on the server; tokens from your laptop do not work there (different key) |
| Migration fails on startup | Only one person should create migrations; pull `develop`, rebuild, redeploy |
