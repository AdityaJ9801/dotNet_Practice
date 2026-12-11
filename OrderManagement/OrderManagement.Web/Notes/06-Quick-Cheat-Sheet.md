# 06 — Quick Revision Cheat Sheet & CLI Commands

> **Goal of this note:** A 2-minute memory refresher before interviews, labs, or extending this mini-project.

---

## 1. End-to-End Flow Trace (Example: Creating an Order)

1. User clicks **+ New order** in `_Layout.cshtml` (`asp-controller="Orders" asp-action="Create"`).
2. Browser sends `GET /Orders/Create`.
3. `OrdersController.Create()` (`[HttpGet]`) calls `FillProductLinesAsync` -> loads `Products` via `_db.Products.AsNoTracking()` -> sends `CreateOrderViewModel` to `Views/Orders/Create.cshtml`.
4. User types quantities (`Lines[0].Quantity`, `Lines[1].Quantity`) and clicks **Place order**.
5. Browser sends `POST /Orders/Create` with form fields + hidden `__RequestVerificationToken`.
6. `[ValidateAntiForgeryToken]` verifies the token; Model Binding populates `CreateOrderViewModel`.
7. `OrdersController.Create(model)` (`[HttpPost]`):
   - Filters `Quantity > 0`, checks `ModelState.IsValid`, loads matching `Product` rows from SQL Server.
   - Verifies stock, creates `OrderItem` snapshots (`ProductName`, `UnitPrice`), computes `order.Total`, deducts `product.Stock`.
   - Calls `_db.Orders.Add(order)` and `await _db.SaveChangesAsync()` (one atomic SQL transaction).
   - Sets `TempData["Success"] = ...` and returns `RedirectToAction(nameof(Details), new { id = order.Id })` (**PRG pattern**).
8. Browser follows redirect to `GET /Orders/Details/{id}`.
9. `OrdersController.Details(id)` loads the order + `.Include(o => o.Items)`, computes allowed `NextSteps(order.Status)`, and renders `Views/Orders/Details.cshtml` with the green flash banner from `_Layout.cshtml`.

---

## 2. C# & .NET Syntax Quick Decoder

| Syntax Seen in Project | Plain-English Meaning | Example in Project |
|---|---|---|
| `async Task<IActionResult>` | Non-blocking controller method returning an HTTP response. | `Controllers/OrdersController.cs` |
| `await ...ToListAsync()` | Wait for SQL Server without freezing the web server thread. | `HomeController.cs` |
| `public record Foo(...)` | Compact, immutable data class (great for read-only ViewModels). | `ViewModels/DashboardViewModel.cs` |
| `public decimal LineTotal => ...` | Read-only computed property (no setter, not stored in DB). | `Models/OrderItem.cs` |
| `Order?` / `string?` | Nullable type (`null` is allowed; enabled by `<Nullable>enable</Nullable>`). | `OrderItem.Order`, `OrdersController.Index(OrderStatus? status)` |
| `a ?? b` | Null-coalescing: use `a` if not null, otherwise `b`. | `Program.cs` (`GetConnectionString("Default") ?? throw ...`) |
| `a?.b` | Null-conditional: access `b` only if `a` is not null. | `HomeController.Error()` (`Activity.Current?.Id`) |
| `is null` / `is string ok` | Pattern matching for null check or safe type-cast into variable `ok`. | `Views/Shared/_Layout.cshtml` |
| `nameof(Index)` | Compiler-checked string `"Index"` (refactor-safe). | `ProductsController.cs` |
| `$"Order #{order.Id}"` | String interpolation (inserts C# values inside `{ }`). | `OrdersController.cs` |
| `55000m` | `m` suffix marks a literal number as `decimal` (not `int`/`double`). | `Data/AppDbContext.cs` |
| `current switch { ... }` | Switch expression returning a value cleanly. | `OrdersController.NextSteps` |
| `[OrderStatus.Paid, ...]` | C# 12+ collection expression creating a `List<OrderStatus>`. | `OrdersController.NextSteps` |

---

## 3. Essential `dotnet` CLI Commands

Run these inside `OrderManagement.Web/`:

```powershell
# Build the project (check for compiler errors)
dotnet build

# Run the app locally (uses Properties/launchSettings.json)
dotnet run
dotnet run --launch-profile https

# Watch mode (auto-rebuilds/reloads when you edit files)
dotnet watch

# Entity Framework Core Migrations
dotnet ef migrations add <MigrationName>   # Create a new migration after editing Models/
dotnet ef database update                  # Apply migrations to SQL Server manually
dotnet ef migrations list                  # See applied vs pending migrations
dotnet ef migrations remove                # Undo the last unapplied migration
```

> **Note:** If `dotnet ef` is not installed globally yet, install it once with:
> `dotnet tool install --global dotnet-ef`

---

## 4. Ideas for Your Next Mini-Project Extensions

When you want to practice more .NET MVC skills on top of this project:
1. **Clean up** the unused `.cshtml.cs` stub files in `Views/` and remove `.HasPrecision(18, 2)` from `Product.Name` in `AppDbContext.cs` (replace with `.HasMaxLength(100)`).
2. **Add a `Customer` entity** (`Models/Customer.cs`) and link `Order.CustomerId` to a real dropdown instead of typing a number.
3. **Add Search & Pagination** on `/Products` and `/Orders`.
4. **Add Unit Tests** by creating an `OrderManagement.Tests` xUnit project inside `OrderManagement.Web.slnx`!
