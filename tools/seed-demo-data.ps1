# File: tools/seed-demo-data.ps1
# Owner: Mehreen
# Fills an EMPTY database with known demo data, using the API itself
# (so every rule - validation, opening stock movements - runs exactly as in the app).
#
# Run from E:\OrderMind while the API is running:
#   powershell -ExecutionPolicy Bypass -File tools\seed-demo-data.ps1
# Another address:
#   powershell -ExecutionPolicy Bypass -File tools\seed-demo-data.ps1 -BaseUrl http://localhost:5050/api

param(
    [string]$BaseUrl = "http://localhost:5050/api"
)

$ErrorActionPreference = "Stop"

function Post-Json($path, $body) {
    $json = $body | ConvertTo-Json -Depth 5
    try {
        return Invoke-RestMethod -Method Post -Uri "$BaseUrl$path" -Body $json -ContentType "application/json; charset=utf-8"
    }
    catch {
        $message = $_.ErrorDetails.Message
        if (-not $message) { $message = $_.Exception.Message }
        Write-Host "  FAILED $path : $message" -ForegroundColor Red
        return $null
    }
}

# ---------- Check the API is up and the database is empty ----------
try {
    $existing = Invoke-RestMethod -Uri "$BaseUrl/products?pageSize=1"
}
catch {
    Write-Host "Cannot reach the API at $BaseUrl. Start it first:" -ForegroundColor Red
    Write-Host "  dotnet run --project OrderMind.Api --urls http://0.0.0.0:5050"
    exit 1
}

if ($existing.total -gt 0) {
    Write-Host "The database already has $($existing.total) products. Reset it first (see docs/test-run.md, step S1)." -ForegroundColor Yellow
    exit 1
}

# ---------- Products ----------
# Stock / min chosen so the low-stock list is known in advance:
#   Atta 4/10 (short 6), Chai Patti 2/8 (short 6), Chawal 0/5 (short 5, out of stock), Daal 25/25 (at minimum)
$products = @(
    @{ name = "Cheeni 50kg";          sku = "CH-50";  aliases = @("cheeni", "sugar", "shakar"); unit = "bag";    price = 7500; stockQty = 40; minStock = 10 },
    @{ name = "Atta 20kg";            sku = "AT-20";  aliases = @("atta", "flour");             unit = "bag";    price = 2400; stockQty = 4;  minStock = 10 },
    @{ name = "Ghee 5L";              sku = "GH-5";   aliases = @("ghee", "banaspati");         unit = "tin";    price = 2600; stockQty = 12; minStock = 4 },
    @{ name = "Chawal Basmati 10kg";  sku = "CB-10";  aliases = @("chawal", "rice");            unit = "bag";    price = 3400; stockQty = 0;  minStock = 5 },
    @{ name = "Daal Chana 1kg";       sku = "DC-1";   aliases = @("daal", "chana");             unit = "packet"; price = 320;  stockQty = 25; minStock = 25 },
    @{ name = "Cooking Oil 5L";       sku = "CO-5";   aliases = @("oil", "tel");                unit = "tin";    price = 2900; stockQty = 18; minStock = 6 },
    @{ name = "Cheeni Brown 1kg";     sku = "CBR-1";  aliases = @("brown sugar");               unit = "packet"; price = 260;  stockQty = 30; minStock = 10 },
    @{ name = "Chai Patti 950g";      sku = "CP-950"; aliases = @("chai", "tea", "patti");      unit = "packet"; price = 1450; stockQty = 2;  minStock = 8 }
)

Write-Host "Creating products..."
$madeProducts = 0
foreach ($p in $products) {
    $created = Post-Json "/products" $p
    if ($created) {
        Write-Host ("  #{0,-3} {1}" -f $created.id, $created.name)
        $madeProducts++
    }
}

# ---------- Customers ----------
$customers = @(
    @{ name = "Ahmed Raza";   shopName = "Raza General Store"; phone = "+92 300 1234567"; address = "Shop 12, Liberty Market, Lahore" },
    @{ name = "Bilal Khan";   shopName = "Khan Kiryana";       phone = "0321-7654321" },
    @{ name = "Sana Traders"; phone = "3339876543";            notes = "Pays weekly" },
    @{ name = "Usman Ali";    shopName = "Ali Store";          phone = "0345 1112233" },
    @{ name = "Fatima Bibi";  shopName = "Bibi Mart";          phone = "03011234500" }
)

Write-Host "Creating customers..."
$madeCustomers = 0
foreach ($c in $customers) {
    $created = Post-Json "/customers" $c
    if ($created) {
        Write-Host ("  #{0,-3} {1}  {2}" -f $created.id, $created.name, $created.phone)
        $madeCustomers++
    }
}

Write-Host ""
if ($madeProducts -eq $products.Count -and $madeCustomers -eq $customers.Count) {
    Write-Host "Done: $madeProducts products, $madeCustomers customers." -ForegroundColor Green
}
else {
    Write-Host "Finished with problems: $madeProducts/$($products.Count) products, $madeCustomers/$($customers.Count) customers." -ForegroundColor Yellow
}
