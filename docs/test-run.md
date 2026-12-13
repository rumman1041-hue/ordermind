# Full test run: Mehreen's part

Run this before every demo, from top to bottom, on a **real phone**.
Every expected result assumes the demo data from `tools/seed-demo-data.ps1`.
For each check, write **P** (pass) or **F** (fail). Every **F** gets a GitHub issue; write its number.

Run date: 12/13/2026____________   Build/branch: ____________   Phone: ____________

---

## Setup

| # | Do this | Expected | P/F | Issue |
|---|---|---|---|---|
| S1 | Stop the API. Reset the database: `cd E:\OrderMind\backend` then `dotnet ef database drop --force --project OrderMind.Infrastructure --startup-project OrderMind.Api` then `dotnet ef database update --project OrderMind.Infrastructure --startup-project OrderMind.Api` | Ends with `Done.` | | |
| S2 | `dotnet test` | **126 passed**, 0 failed | | |
| S3 | Start the API: `dotnet run --project OrderMind.Api --urls http://0.0.0.0:5050` | `Now listening on: http://0.0.0.0:5050` | | |
| S4 | New terminal: `cd E:\OrderMind` then `powershell -ExecutionPolicy Bypass -File tools\seed-demo-data.ps1` | Green `Done: 8 products, 5 customers.` | | |
| S5 | Start the app: `cd E:\OrderMind\mobile` then `npx expo start -c`; scan the QR code | App opens on **OrderMind** home | | |

## A. Home

| # | Do this | Expected | P/F | Issue |
|---|---|---|---|---|
| A1 | Look at the home screen | 3 tiles: Products, Customers, Low stock. Low stock shows orange badge **4** | | |

## B. Products

| # | Do this | Expected | P/F | Issue |
|---|---|---|---|---|
| B1 | Open **Products** | "8 products", in this order: Atta 20kg, Chai Patti 950g, Chawal Basmati 10kg, Cheeni 50kg, Cheeni Brown 1kg, Cooking Oil 5L, Daal Chana 1kg, Ghee 5L | | |
| B2 | Look at the badges | **Low stock** on Atta, Chai Patti, Chawal, Daal only | | |
| B3 | Search `sugar` | Cheeni 50kg **first** (exact alias), then Cheeni Brown 1kg | | |
| B4 | Search `CHEE` | Cheeni 50kg, Cheeni Brown 1kg | | |
| B5 | Search `tel` | Cooking Oil 5L only | | |
| B6 | Search `xyz` | "No products match "xyz"." | | |
| B7 | Clear search, tap **Price ↑** | Cheeni Brown 260 → Daal 320 → Chai 1,450 → Atta 2,400 → Ghee 2,600 → Oil 2,900 → Chawal 3,400 → Cheeni 7,500 | | |
| B8 | Tap **Stock ↓** | Cheeni 40 → Cheeni Brown 30 → Daal 25 → Oil 18 → Ghee 12 → Atta 4 → Chai 2 → Chawal 0 | | |
| B9 | **+ Add**: name empty, price `0`, tap Add | Red errors under Name, Unit and Price; nothing saved | | |
| B10 | **+ Add** with SKU `CH-50` (name `Test`, unit `bag`, price `10`) | Red **server** error under SKU: "Another product already uses this SKU." | | |
| B11 | **+ Add**: `Namak 800g`, SKU `NM-800`, aliases `namak, salt`, unit `packet`, price `90`, stock `50`, min `10` | Back on list, "9 products", Namak listed | | |
| B12 | Tap Namak, price `95`, **Save changes** | List shows Rs 95.00; stock still 50 | | |
| B13 | Tap Namak → **Delete product** → Delete | Gone; "8 products" | | |
| B14 | Pull the list down | Spinner, then list reloads | | |
| B15 | Swagger: GET `/api/products` with `pageSize` 3, `page` 3 | 2 items, `"total": 8`, `"page": 3` | | |

## C. Customers

| # | Do this | Expected | P/F | Issue |
|---|---|---|---|---|
| C1 | Open **Customers** | "5 customers": Ahmed Raza, Bilal Khan, Fatima Bibi, Sana Traders, Usman Ali | | |
| C2 | Search `khan` | Bilal Khan | | |
| C3 | Search `4567` | Ahmed Raza only | | |
| C4 | Search `+92 345 1112233` | Usman Ali (full number: HashTable lookup) | | |
| C5 | **+ Add**: name `Test`, phone `0300-1234567` | Red **server** error: "Ahmed Raza already has this phone number." | | |
| C6 | **+ Add**: name empty, phone `12345` | Red errors under Name and Phone; nothing sent | | |
| C7 | Tap **Ahmed Raza** | Shop, `0300 1234567`, address; **0 Orders**, **Rs 0.00**, "No orders yet." | | |
| C8 | Tap **Call**, then come back; tap **WhatsApp** | Dialer opens with the number; WhatsApp opens a chat | | |
| C9 | Sana Traders → **Edit** → address `Anarkali, Lahore` → Save | Detail shows the address | | |
| C10 | Usman Ali → **Delete customer** → Delete | Gone; "4 customers" | | |
| C11 | **+ Add**: `Usman Ali`, phone `03451112233` | Back in the list (the deleted customer was **restored**) | | |

## D. Stock

| # | Do this | Expected | P/F | Issue |
|---|---|---|---|---|
| D1 | Products → Atta → **Stock in / out** | Current stock **4**, minimum 10 | | |
| D2 | **Stock in**, quantity `10`, note `From Al-Noor` | Preview "4 → 14 bag"; after saving, the form shows **14** | | |
| D3 | Back to list | Atta has **no** Low stock badge now | | |
| D4 | Atta → Stock in / out → **Stock out**, `20` | Red "Only 14 in stock." (nothing sent) | | |
| D5 | Ghee → Stock in / out → **Count**, `12` | "Same as current stock. Nothing to change." | | |
| D6 | Ghee → **Count**, `11`, note `1 tin leaking` → Save | Stock **11** | | |
| D7 | Atta's Stock screen → **History** | 2 rows, newest first: Stock in **+10**, balance 14, "From Al-Noor"; Stock in **+4**, balance 4, "Opening stock" | | |
| D8 | Ghee's **History** | Top row: Count **→ 11**, note "Counted 11 (was 12): 1 tin leaking" | | |

## E. Low stock

| # | Do this | Expected | P/F | Issue |
|---|---|---|---|---|
| E1 | Home | Low stock badge **3** | | |
| E2 | Open **Low stock** | "3 products need restocking", in order: Chai Patti 950g (short by 6), Chawal Basmati 10kg (**Out of stock**, red edge), Daal Chana 1kg (At minimum) | | |
| E3 | Chai Patti → **Restock** | Stock screen on **Stock in** with **6** filled in; preview "2 → 8" | | |
| E4 | Save, come back to Low stock | Chai Patti is still listed but now **"At minimum"** (8 = min 8), below Chawal | | |
| E5 | Tap the **Chawal** row (not Restock) | History: "No stock changes yet." (created with 0 stock) | | |
| E6 | Chawal → Restock `10` | Chawal disappears from the list; Home badge **2** | | |

> E4 is the current rule (low = stock **≤** minimum), so restocking only the shortfall leaves the product on the list. If the team thinks Restock should suggest more, log it as an **enhancement** issue (see section H).

## F. Orders (dev endpoints in Swagger until Abeera's orders exist)

First note the ids of **Cheeni 50kg**, **Ghee 5L** and **Daal Chana 1kg** with GET `/api/products`.

| # | Do this | Expected | P/F | Issue |
|---|---|---|---|---|
| F1 | POST `/api/dev/inventory/deduct` `{ "orderId": 900, "items": [ {"productId": CHEENI, "quantity": 5}, {"productId": GHEE, "quantity": 2} ] }` | 200. Phone: Cheeni **35**, Ghee **9** | | |
| F2 | deduct `{ "orderId": 901, "items": [ {"productId": CHEENI, "quantity": 1}, {"productId": DAAL, "quantity": 999} ] }` | **409** naming Daal. Cheeni still **35** (all or nothing) | | |
| F3 | deduct order 900 again (F1 body) | **409** "already deducted" | | |
| F4 | POST `/api/dev/inventory/return` with the F1 body | 200. Cheeni **40**, Ghee **11** | | |
| F5 | return again (F1 body) | **409**; Cheeni still 40 | | |
| F6 | Phone: Cheeni's History | "Order cancelled #900" **+5** on top, "Order confirmed #900" **−5** below it; nothing for #901 | | |

## G. Rules and robustness

| # | Do this | Expected | P/F | Issue |
|---|---|---|---|---|
| G1 | Swagger POST `/api/products` with `"price": "abc"` | **400** `{"error": "Invalid input.", "details": {...}}` | | |
| G2 | Swagger GET `/api/products/9999` and `/api/customers/9999` | **404** in the error format | | |
| G3 | Look at any `createdAt` in Swagger | Ends with **`Z`** (UTC) | | |
| G4 | **Business isolation.** Stop the API. In `OrderMind.Api\appsettings.Development.json` add `"Dev": { "BusinessId": 2 },` after the first `{`. Start the API, then pull to refresh on the phone | Products **0**, Customers **0**, Low stock "All stocked up ✓". Swagger GET `/api/products/{Cheeni's id}` → **404** | | |
| G5 | Remove the `"Dev"` line again, restart the API | All data back | | |
| G6 | Stop the API; on the phone pull to refresh on Products, Customers, Low stock | Red "Cannot reach the server…" banner; no crash | | |
| G7 | Start the API; tap the banner | Lists load again | | |
| G8 | Open every form (product, customer, stock), tap the lowest field | Keyboard never hides the field you are typing in; you can scroll to Save | | |

## H. Finish

| # | Do this | Expected | P/F | Issue |
|---|---|---|---|---|
| H1 | SSMS: ledger check (`docs/inventory-integration-check.md` section 4) | Every row **OK** | | |
| H2 | Count the F results | Every F has an issue number | | |
| H3 | Add one row to `docs/test-plan.md` section 7, e.g. `Full test run (docs/test-run.md): 63 checks, 61 pass, 2 issues (#1, #2)` | Done | | |

---

## Logging a bug (every F)

1. GitHub repo → **Issues** → **New issue**.
2. **Title:** `[Module] short description`, e.g. `[Low stock] Badge not updated after restock`.
3. **Body:** the bug template from `docs/test-plan.md` section 6 (steps, expected, actual, phone, screenshot).
4. **Label:** `bug` (it is broken) or `enhancement` (it works, but could be better).
5. **Assignee:** the owner of that module (yourself for all of the above).
6. Fix it, test again, then close the issue with a comment like `Fixed in <commit>; B3 passes`.
