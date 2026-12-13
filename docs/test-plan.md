# OrderMind AI: Test Plan

Owner: Mehreen (quality lead). Last updated: 2026-12-12.

This plan says what must be tested in each module, how, and before which demo. Every member tests their own module before opening a pull request. Mehreen runs the full plan before each demo and logs failures as GitHub issues.

## 1. Kinds of testing

| Kind | Tool | Who writes it | When it runs |
|---|---|---|---|
| Unit tests (data structures, services) | xUnit in `backend/OrderMind.Tests` | Owner of the code | Every pull request (`dotnet test`) |
| API tests | Swagger with a JWT token | Owner of the endpoint | Before the pull request |
| Screen tests | Expo Go on a real Android phone | Owner of the screen | Before the pull request |
| Full run (end to end) | Phone + cloud test server | Mehreen | Before each demo |

## 2. Rules for every pull request

- `dotnet test` passes with no failing tests.
- Any pull request that changes `OrderMind.Dsa` includes tests for the change. Mehreen reviews it.
- New endpoints are tested in Swagger with both an Owner and a Staff token.
- No passwords, API keys or connection strings in the code.

## 3. Rules that apply to every endpoint

| # | Check | Expected result |
|---|---|---|
| G1 | Call without a token | 401 |
| G2 | Staff calls an Owner-only endpoint | 403 |
| G3 | Business A asks for a record of business B by Id | 404 (never shows B's data) |
| G4 | Invalid input | 400 with `{"error": "...", "details": {}}` |
| G5 | List endpoint | Returns `{items, total, page}` |
| G6 | Money values | 2 decimal places |
| G7 | Dates | ISO 8601 UTC (end in `Z`) |

## 4. Module tests

### 4.1 Data structures (Mehreen), unit tests

| Structure | Cases to cover |
|---|---|
| HashTable | empty table; add and get; update existing key; missing key (Get throws, TryGet returns false); remove existing and missing key; Contains; many keys in one bucket (collision); resize after load factor 0.75 keeps every item; null key rejected; Count is correct after add/remove |
| Linear search | found first, middle, last; not found; empty list |
| Binary search | found; not found; empty list; one item; first and last items |
| Merge sort / Quick sort | empty; one item; already sorted; reverse sorted; duplicates; custom comparer (by price, by name); result matches the expected order |
| Low-stock min-heap | empty heap; insert and peek; extract gives most-short product first; equal priorities; many inserts then extract all in order |

### 4.2 Products and stock (Mehreen)

| # | Test | Expected |
|---|---|---|
| P1 | Create product with valid data | 201, product returned |
| P2 | Create with empty name, price 0, or stock -1 | 400 |
| P3 | Duplicate SKU in the same business | 400 |
| P4 | Search "cheeni" when product is "Cheeni" | Found (lower-case + trim) |
| P5 | Search by alias "sugar" | Finds "Cheeni" |
| P6 | Sort by name / price / stock | Correct order |
| P7 | Page 2 of the list | Correct items, correct total |
| P8 | Delete product | Hidden from the list; old orders still show it |
| P9 | Stock in 10 | StockQty +10, one StockMovement row |
| P10 | Stock out more than in stock | 409, nothing changes |
| P11 | Low-stock list | Only products at or below MinStock, most short first |

### 4.3 Inventory service (Mehreen, used by Abeera)

| # | Test | Expected |
|---|---|---|
| I1 | Deduct an order where all items are in stock | Every StockQty goes down; one OrderDeduct movement per item |
| I2 | Deduct where one item is short | `InsufficientStockException` (API 409); **no** stock changes for any item |
| I3 | Return a cancelled order | Stock goes back; OrderReturn movements written |
| I4 | Confirm then cancel in the app | Stock returns to the starting value |

### 4.4 Customers (Mehreen)

| # | Test | Expected |
|---|---|---|
| C1 | Create customer | 201 |
| C2 | Same phone twice in one business | 400 |
| C3 | Phone typed as `+92 300 1234567` | Saved and found as `03001234567` |
| C4 | Search by part of the name | Found |
| C5 | Search by phone | Found |
| C6 | Customer detail | Order history and total spent are correct |

### 4.5 Other modules

Each owner fills in their own table here before Sprint 2 ends, using the same format.

- Auth, business, users, routes and areas (Rumman): login, wrong password, token expiry, roles.
- Orders, invoices and PDF (Abeera): create, confirm, cancel, totals, PDF opens.
- AI order matching and autocomplete (Momina): exact name, alias, spelling mistakes, Urdu/Roman Urdu text, unknown product.

## 5. Before each demo

1. Pull `develop`, run `dotnet test`: all pass.
2. Reset the test database with seed data.
3. Run section 3 and every table in section 4 on a real phone against the cloud test server.
4. Log each failure as a GitHub issue: title, steps, expected, actual, screenshot; assign to the owner; label `bug`.
5. Re-test fixed issues and close them.

## 6. Bug report template

```
Title: [Module] short description
Steps: 1. ... 2. ... 3. ...
Expected:
Actual:
Phone / build:
Screenshot:
```

## 7. Results log

| Date | Sprint | What was tested | Result | By |
|---|---|---|---|---|
| 2026-12-12 | 1 | Products, StockMovements, Customers tables: insert, negative stock rejected, duplicate phone rejected (SSMS) | Pass | Mehreen |
| 2026-12-12 | 1 | HashTable unit tests (`dotnet test`) | 12/12 pass | Mehreen |

| 2026-12-12 | 2 | Linear/binary search and merge/quick sort unit tests | 30/30 pass | Mehreen |

| 2026-12-12 | 2 | Product API P1–P10 in Swagger | Pass | Mehreen |

| 2026-12-12 | 2 | Product list and form screens S1–S11 on phone | Pass | Mehreen |

| 2026-12-12 | 3 | PhoneNumber unit tests | 15/15 pass | Mehreen |
| 2026-12-12 | 3 | Customer API C1–C13 in Swagger | Pass | Mehreen |

| 2026-12-12 | 3 | Customer list, detail and form screens U1–U12 on phone | Pass | Mehreen |

| 2026-12-12 | 3 | StockService database tests (transactions, rollback) | 11/11 pass | Mehreen |
| 2026-12-12 | 3 | Stock in/out K1–K10 (Swagger, SSMS, phone) | Pass | Mehreen |

| 2026-12-12 | 3 | InventoryService database tests (all-or-nothing, double confirm/cancel, joined transaction) | 16/16 pass | Mehreen |
| 2026-12-12 | 3 | Deduct/Return D1–D6 in Swagger | Pass | Mehreen |

| 2026-12-13 | 3 | ProductSearchIndex unit tests | 21/21 pass | Mehreen |
| 2026-12-13 | 3 | Product lookup L1–L7 in Swagger + phone search | Pass | Mehreen |

| 2026-12-13 | 4 | MinHeap unit tests | 13/13 pass | Mehreen |
| 2026-12-13 | 4 | StockReportService database tests | 8/8 pass | Mehreen |
| 2026-12-13 | 4 | Low-stock and movements H1–H6 in Swagger | Pass | Mehreen |

| 2026-12-13 | 4 | Low-stock, restock and history screens W1–W9 on phone | Pass | Mehreen |

| 2026-12-13 | 4 | End-to-end confirm/cancel via dev endpoints E1–E10 (Swagger + phone + ledger check) | Pass | Mehreen |