# Integration notes: Mehreen's part

Branch to merge: **`feature/mehreen`** (contains all of Sprints 1–4).
Use this file on integration day as a checklist. Tick each box as you go.

---

## 1. Agree on these first (before merging anything)

| Item | Mehreen's branch uses | Agreed team value |
|---|---|---|
| .NET | **10** | |
| EF Core packages | **10.*** (`--version 10.*`, because 11.x needs .NET 11) | |
| `BusinessId` type | **`int`** in `Product`, `StockMovement`, `Customer`, `ICurrentUser` | |
| Error format | `{"error": "...", "details": {"field": ["message"]}}` (`ErrorResponse`) | |
| List format | `{"items": [...], "total": n, "page": n}` (`PagedResult<T>`) | |
| Expo SDK | **58** (`react-native` 0.88, React Navigation 7) | |
| Test SQL Server | `localhost\MSSQLSERVER01` (others set `ORDERMIND_TEST_SERVER`) | |

If the team's `BusinessId` is a `Guid`, change it in the 3 entities, `ICurrentUser`,
`SqlTestDatabase.NewBusinessId()` and `TestCurrentUser`, then recreate the migration (step 3.2).

---

## 2. Files: what to keep, merge or replace

### A. Mehreen's own: keep as they are
- `OrderMind.Dsa/*`: HashTable, Searching, Sorting, MinHeap
- `OrderMind.Core/Entities/` Product, StockMovement, Customer
- `OrderMind.Core/Common/PhoneNumber.cs`, `InsufficientStockException.cs`
- `OrderMind.Core/DTOs/Products|Customers|Stock/*`
- `OrderMind.Core/Services/` IProductService, IProductLookup, ICustomerService, ICustomerOrderHistory, IStockService, IInventoryService, IStockReportService
- `OrderMind.Infrastructure/Data/Configurations/*` (3 files)
- `OrderMind.Infrastructure/Products|Customers|Inventory/*` (except `NoOrderHistory.cs`, see C)
- `OrderMind.Api/Controllers/` Products, ProductStock, ProductLookup, StockReport, Customers
- `OrderMind.Tests/*` (126 tests)
- `mobile/src/screens/` Product*, Customer*, Stock, Movements, LowStock
- `mobile/src/api/` products, customers, stock, stockReports
- `mobile/src/components/*`, `mobile/src/utils/*`
- `docs/test-plan.md`, `docs/inventory-integration-check.md`

### B. Shared by everyone: keep ONE copy
| File | Note |
|---|---|
| `Api/Program.cs` | Combine everyone's `Add...Module()` lines (step 3.3) |
| `Api/Common/ErrorHandlingMiddleware.cs` | Maps 400 / 404 / 409 / 500 to the error format. Add other members' exception types here. |
| `Core/Common/AppExceptions.cs` | `ValidationFailedException`, `NotFoundException`, `ConflictException`: others can throw these too |
| `Core/Common/ICurrentUser.cs` | Interface only; the class behind it comes from login (C) |
| `Core/DTOs/Common/ErrorResponse.cs`, `PagedResult.cs` | Project-wide formats |
| `OrderMind.slnx`, `*.csproj` | Keep the version with all 5 projects and all packages (step 3.1) |

### C. Stand-ins: REPLACE with the real owner's version
| Mehreen's stand-in | Real owner | What to do |
|---|---|---|
| `Infrastructure/Data/AppDbContext.cs` | Rumman | Use Rumman's DbContext; add Mehreen's 3 tables (step 3.2), delete this file |
| `Infrastructure/Migrations/*` | Rumman | Delete; recreate migrations from the combined model (step 3.2) |
| `Api/Common/DevCurrentUser.cs` (always business 1) | Rumman (JWT) | Register Rumman's token-based `ICurrentUser`; delete this file (step 3.4) |
| `Infrastructure/Customers/NoOrderHistory.cs` (always empty) | Abeera | Register Abeera's `ICustomerOrderHistory`; delete this file (step 3.5) |
| `Api/Controllers/DevInventoryController.cs` | Abeera | Delete once order confirm/cancel call `IInventoryService` |
| `mobile/src/theme.js` | Momina | Keep Momina's; make sure it has the keys in step 3.6 |
| `mobile/src/navigation/AppNavigator.js` | Momina | Add Mehreen's screens to Momina's navigator (step 3.6) |
| `mobile/src/screens/HomeScreen.js` | Momina | Replace with Momina's home/tabs; keep the low-stock badge idea if wanted |
| `mobile/src/api/client.js` | Momina | Keep one axios client; it must export what step 3.6 lists |
| `mobile/src/config.js` (Mehreen's laptop IP) | Team | One API address for everyone (the cloud test server) |

---

## 3. Step by step

### 3.1 Projects and packages
- [ ] One `OrderMind.slnx` listing Api, Core, Infrastructure, Dsa, Tests.
- [ ] Project references: Infrastructure → Core, Dsa · Api → Core, Infrastructure · Tests → Core, Infrastructure, Dsa.
- [ ] Packages present (all version 10.* where Microsoft):
  - Infrastructure: `Microsoft.EntityFrameworkCore.SqlServer`
  - Api: `Microsoft.EntityFrameworkCore.Design`, `Swashbuckle.AspNetCore`
- [ ] `dotnet build` succeeds.

### 3.2 Database
- [ ] In Rumman's DbContext:
  ```csharp
  public DbSet<Product> Products => Set<Product>();
  public DbSet<StockMovement> StockMovements => Set<StockMovement>();
  public DbSet<Customer> Customers => Set<Customer>();
  ```
  and in `OnModelCreating`:
  ```csharp
  modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
  ```
  (This picks up Mehreen's 3 configuration files automatically.)
- [ ] Mehreen's services and tests use the name **`AppDbContext`** in namespace
      `OrderMind.Infrastructure.Data`. If Rumman's has another name, rename in those files
      (search for `AppDbContext`).
- [ ] Delete Mehreen's `AppDbContext.cs` and `Migrations/` folder.
- [ ] Nobody has real data yet, so the simplest path: one fresh migration for the combined model:
  ```powershell
  dotnet ef migrations add InitialCreate --project OrderMind.Infrastructure --startup-project OrderMind.Api
  dotnet ef database drop --project OrderMind.Infrastructure --startup-project OrderMind.Api
  dotnet ef database update --project OrderMind.Infrastructure --startup-project OrderMind.Api
  ```
- [ ] Later (week 6): add `Customer.AreaId` (nullable int, foreign key to Rumman's `Areas`) in a new migration.

### 3.3 Program.cs
- [ ] Contains (plus everyone else's modules):
  ```csharp
  builder.Services.AddProductsModule();
  builder.Services.AddCustomersModule();
  builder.Services.AddInventoryModule();
  ```
- [ ] `app.UseMiddleware<ErrorHandlingMiddleware>();` is the **first** line of the pipeline.
- [ ] The `InvalidModelStateResponseFactory` block is kept (bad JSON → error format).

### 3.4 Login (Rumman)
- [ ] Rumman's class implements `OrderMind.Core.Common.ICurrentUser` and returns `BusinessId` from the JWT.
- [ ] Register it instead of `DevCurrentUser`; delete `DevCurrentUser.cs`.
- [ ] Add `[Authorize]` to Mehreen's 5 controllers. Owner-only actions (if agreed):
      product create/update/delete, stock adjust. Staff: everything else.
- [ ] `mobile/src/api/client.js`: add the token to every request (the comment marks the place).

### 3.5 Orders (Abeera)
- [ ] Follow `docs/inventory-integration-check.md` section 1 (confirm → `DeductAsync`, cancel → `ReturnAsync`).
- [ ] Abeera's class implements `ICustomerOrderHistory.GetOrdersAsync(businessId, customerId)`
      returning `CustomerOrderSummaryDto(OrderId, CreatedAt, Status, Total)`.
- [ ] In `CustomersModule.cs`, replace
      `services.AddScoped<ICustomerOrderHistory, NoOrderHistory>();` with Abeera's class.
      Delete `NoOrderHistory.cs`.
- [ ] Delete `DevInventoryController.cs`.
- [ ] Run checks X1–X10 in `docs/inventory-integration-check.md`.

### 3.6 Mobile (Momina)
- [ ] **Route names** Mehreen's screens navigate to: keep these names in Momina's navigator
      (or search-and-replace them in Mehreen's screens):
  `ProductList`, `ProductForm`, `Stock`, `Movements`, `LowStock`,
  `CustomerList`, `CustomerDetail`, `CustomerForm`.
  Route params used: `ProductForm {id?}`, `Stock {id, mode?, suggested?}`, `Movements {id, name?}`,
  `CustomerDetail {id}`, `CustomerForm {id?}`.
- [ ] **Theme keys** Mehreen's screens use:
  - `colors`: primary, primaryText, background, card, text, muted, border, danger, dangerBg, warning, warningBg
  - `spacing`: xs, sm, md, lg, xl
  - `fontSize`: small, body, title, heading
- [ ] **API client** must export: `default` (the axios instance), `getErrorMessage(error)`, `getFieldErrors(error)`.
- [ ] Packages: `@react-navigation/native`, `@react-navigation/native-stack`,
      `react-native-screens`, `react-native-safe-area-context`, `axios`.
- [ ] Add Momina's autocomplete to the Product list search box when ready.

### 3.7 AI matching (Momina, backend)
- [ ] Products: `IProductLookup.FindExactAsync(text)`, then `GetAllForMatchingAsync()` for fuzzy matching.
- [ ] Customers: `ICustomerService.FindByPhoneAsync(phone)` (any phone format works).

---

## 4. After merging: must all pass
- [ ] `dotnet build`, then `dotnet test`: at least **126** of Mehreen's tests pass (plus everyone else's).
- [ ] Swagger: every endpoint below works **with a login token**.
- [ ] Phone: full `docs/test-plan.md` run.
- [ ] Ledger check (`docs/inventory-integration-check.md` section 4): every row `OK`.

## 5. Mehreen's endpoints (reference)
| Method | Route | Purpose |
|---|---|---|
| GET | `/api/products?search=&sort=&page=&pageSize=` | List, search, sort |
| GET/POST | `/api/products`, `/api/products/{id}` | Get / create |
| PUT/DELETE | `/api/products/{id}` | Edit / soft delete |
| POST | `/api/products/{id}/stock` | Stock in / out / adjust |
| GET | `/api/products/{id}/movements` | Stock history |
| GET | `/api/products/low-stock` | Low stock, most short first (min-heap) |
| GET | `/api/products/lookup?name=` | Exact name/SKU/alias (AI matching) |
| GET | `/api/products/for-matching` | All products for fuzzy matching |
| GET | `/api/customers?search=&page=&pageSize=` | List, search |
| GET/POST/PUT/DELETE | `/api/customers`, `/api/customers/{id}` | CRUD (soft delete) |
| GET | `/api/customers/{id}/orders` | Order history + total spent |
| GET | `/api/customers/lookup?phone=` | Find by phone (AI matching) |
| POST | `/api/dev/inventory/deduct`, `/return` | **Temporary**, delete at integration |