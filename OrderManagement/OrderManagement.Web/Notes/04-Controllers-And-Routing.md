# 04 — Controllers, Routing & Business Logic (`Controllers/`)

> **Goal of this note:** Master how Controllers handle URLs, inject `AppDbContext`, validate POST forms safely, and update SQL Server.

---

## 1. Core Controller Concepts Used Everywhere

All three controllers (`HomeController`, `ProductsController`, `OrdersController`) inherit from `Microsoft.AspNetCore.Mvc.Controller` and follow the same foundations:

### A. Dependency Injection (Constructor Injection)
```csharp
public class OrdersController : Controller
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db)
    {
        _db = db;
    }
}
```
- You **never** write `new AppDbContext(...)` inside a controller.
- Because `AddDbContext<AppDbContext>` is registered in `Program.cs`, ASP.NET Core creates an `AppDbContext` for each HTTP request and passes it into the constructor automatically.
- `private readonly AppDbContext _db;` — `_db` is a standard C# naming convention for private fields (`readonly` ensures it isn't reassigned later).

### B. Convention-Based Routing (`Program.cs` -> Controller)
From `Program.cs`:
```csharp
pattern: "{controller=Home}/{action=Index}/{id?}"
```
How URLs map to Controller methods (**Actions**):

| HTTP Method & URL | Controller | Action Method | Meaning |
|---|---|---|---|
| `GET /` | `HomeController` | `Index()` | Uses defaults `Home` and `Index` |
| `GET /Products` | `ProductsController` | `Index()` | Default action `Index` |
| `GET /Products/Create` | `ProductsController` | `Create()` | `[HttpGet]` empty form |
| `POST /Products/Create` | `ProductsController` | `Create(ProductFormViewModel model)` | `[HttpPost]` submit |
| `GET /Products/Edit/3` | `ProductsController` | `Edit(int id)` | `id = 3` from `{id?}` |
| `POST /Products/Delete/3` | `ProductsController` | `DeleteConfirmed(int id)` | Mapped via `[ActionName("Delete")]` |
| `GET /Orders?status=Paid` | `OrdersController` | `Index(OrderStatus? status)` | `status` comes from query string |

### C. `async Task<IActionResult>`
Database calls are I/O operations (waiting on SQL Server). Making controller actions `async`:
- Frees the web server thread while waiting for SQL Server (`await _db.Products.ToListAsync()`).
- Returns `IActionResult`, which lets one method return different HTTP results:
  - `View(model)` -> HTTP `200 OK` rendered HTML page
  - `RedirectToAction(...)` -> HTTP `302 Redirect` to another action
  - `NotFound()` -> HTTP `404 Not Found`
  - `BadRequest()` -> HTTP `400 Bad Request`

---

## 2. `HomeController.cs` — Dashboard Metrics

`HomeController.Index()` gathers 5 dashboard values and passes a `DashboardViewModel` to `Views/Home/Index.cshtml`:

```csharp
public async Task<IActionResult> Index()
{
    var productCount = await _db.Products.CountAsync();
    var orderCount = await _db.Orders.CountAsync();
    var lowStockCount = await _db.Products.CountAsync(p => p.Stock < 10);
    var totals = await _db.Orders
        .Where(o => o.Status != OrderStatus.Cancelled)
        .Select(o => o.Total)
        .ToListAsync();
    var revenue = totals.Sum();
    var recent = await _db.Orders
        .OrderByDescending(o => o.Id)
        .Take(5)
        .ToListAsync();

    var model = new DashboardViewModel(productCount, orderCount, revenue, lowStockCount, recent);
    return View(model);
}
```
- **LINQ to SQL (`CountAsync`, `Where`, `Select`, `OrderByDescending`, `Take`)**: EF Core translates these C# expressions into SQL queries (`SELECT COUNT(*)`, `SELECT TOP(5) ... ORDER BY Id DESC`).
- **Why `.Select(o => o.Total).ToListAsync()` then `.Sum()`?** It pulls only the `Total` decimal column into memory (excluding `Cancelled` orders) and sums them in C# (avoiding SQLite/provider decimal `SumAsync` quirks and keeping null/empty handling simple).

---

## 3. `ProductsController.cs` — Full CRUD & Essential Web Patterns

### Pattern 1: The GET / POST Pair
- **`[HttpGet]`** shows a page or form without changing database state (safe to refresh or bookmark).
- **`[HttpPost]`** modifies data (Create, Edit, Delete).

### Pattern 2: `[ValidateAntiForgeryToken]` (CSRF Protection)
```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(ProductFormViewModel model)
```
- Prevents **Cross-Site Request Forgery (CSRF)**.
- Razor `<form method="post">` automatically injects a hidden `__RequestVerificationToken` input (thanks to MVC Tag Helpers). `[ValidateAntiForgeryToken]` rejects any POST that doesn't include that valid token.

### Pattern 3: Post-Redirect-Get (PRG) + `TempData`
```csharp
_db.Products.Add(product);
await _db.SaveChangesAsync();

TempData["Success"] = $"Product '{product.Name}' was added.";
return RedirectToAction(nameof(Index));
```
- **Why redirect instead of `return View("Index")` after saving?**
  If you returned a View directly from a POST, pressing **F5 (Refresh)** in the browser would re-submit the POST and insert a **duplicate product**! Redirecting forces the browser to do a harmless `GET /Products`.
- **`TempData["Success"]`**: Stores a one-time message in a cookie/session that survives **exactly one redirect**, is displayed by `_Layout.cshtml`, and then deletes itself.
- **`nameof(Index)`**: Evaluates to `"Index"` at compile time—so renaming the method updates it safely instead of breaking a hardcoded string.

### Pattern 4: Edit Safety (`[FromRoute]` + EF Core Change Tracking)
```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit([FromRoute] int id, ProductFormViewModel model)
{
    if (id != model.Id)
    {
        return BadRequest();
    }
    ...
    var product = await _db.Products.FindAsync(id);
    if (product is null) return NotFound();

    product.Name = name;
    product.Price = model.Price;
    product.Stock = model.Stock;
    await _db.SaveChangesAsync();
```
- **`[FromRoute] int id`**: Forces `id` to come strictly from the URL (`/Products/Edit/3`), not from the hidden `<input name="Id">` form field, so the `id != model.Id` tamper check actually works.
- **Change Tracking**: When `FindAsync(id)` loads `product`, EF Core watches it. Changing `product.Name`, `Price`, and `Stock` and calling `SaveChangesAsync()` automatically generates an `UPDATE Products SET ... WHERE Id = @id` statement.

### Pattern 5: Two-Step Delete & `[ActionName("Delete")]`
- `GET /Products/Delete/3` -> `Delete(int id)`: Shows a confirmation screen (never delete on a GET link!). Passes `ViewBag.UsedInOrders` (number of `OrderItem` rows referencing this product).
- `POST /Products/Delete/3` -> `DeleteConfirmed(int id)`:
  Because C# does not allow two methods with the exact same signature (`Delete(int id)` twice), the POST method is named `DeleteConfirmed`, and `[ActionName("Delete")]` tells MVC to route `/Products/Delete/3` POST requests to it!

> **Note on Namespace in `ProductsController.cs`:** Notice line 28 uses `namespace OrderManagement.Mvc.Controllers;` (whereas `HomeController` and `OrdersController` use `OrderManagement.Web.Controllers`). In C#, controllers are discovered by inheriting from `Controller` and ending in `Controller`, so both work, though keeping namespaces consistent (`OrderManagement.Web.Controllers`) is a good habit.

---

## 4. `OrdersController.cs` — Filtering, Transactions & State Machine

### A. Dynamic Filtering (`IQueryable<Order>`)
```csharp
public async Task<IActionResult> Index(OrderStatus? status)
{
    IQueryable<Order> query = _db.Orders;

    if (status.HasValue)
    {
        query = query.Where(o => o.Status == status.Value);
    }

    var orders = await query
        .OrderByDescending(o => o.Id)
        .ToListAsync();

    ViewBag.ActiveStatus = status;
    return View(orders);
}
```
- `IQueryable<Order>` builds the SQL query step-by-step **without hitting the database yet**. Only when `.ToListAsync()` runs does EF Core execute the final `SELECT ... WHERE Status = ... ORDER BY Id DESC`.

### B. Eager Loading with `.Include(...)`
```csharp
var order = await _db.Orders
    .Include(o => o.Items)
    .FirstOrDefaultAsync(o => o.Id == id);
```
- By default, EF Core does **not** load navigation lists (`order.Items` would be empty!). `.Include(o => o.Items)` tells EF Core to SQL `JOIN OrderItems` and populate `order.Items`.

### C. Placing an Order (`Create` POST)
Look at the smart sequence inside `OrdersController.Create(CreateOrderViewModel model)`:
1. Filter chosen lines: `var chosen = model.Lines.Where(l => l.Quantity > 0).ToList();`
2. If `chosen.Count == 0` or `!ModelState.IsValid`, re-populate product details via `FillProductLinesAsync(model)` (keeping typed quantities!) and return `View(model)`.
3. Load the real `Product` records from SQL Server in one query (`Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id)`).
4. Check stock (`if (product.Stock < line.Quantity)`).
5. Build `OrderItem` **snapshots** (`ProductName`, `UnitPrice`), add to `order.Total`, and **deduct stock** (`product.Stock -= line.Quantity`).
6. Call `_db.Orders.Add(order)` and `await _db.SaveChangesAsync()` **once** at the end — EF Core wraps the `INSERT Order`, `INSERT OrderItems`, and `UPDATE Products` inside a single SQL transaction! If anything fails, nothing is half-saved.

### D. Order Lifecycle State Machine (`NextSteps` + `UpdateStatus`)
```csharp
private static List<OrderStatus> NextSteps(OrderStatus current)
    => current switch
    {
        OrderStatus.Pending   => [OrderStatus.Paid, OrderStatus.Cancelled],
        OrderStatus.Paid      => [OrderStatus.Shipped, OrderStatus.Cancelled],
        OrderStatus.Shipped   => [OrderStatus.Delivered],
        _                     => []
    };
```
- Uses a modern C# **switch expression** and **collection expressions** (`[...]`).
- Enforces valid transitions on the server (`if (!NextSteps(order.Status).Contains(newStatus))` -> reject with `TempData["Error"]`).
- **Automatic Restock on Cancel**: When transitioning to `OrderStatus.Cancelled`, it loops over `order.Items` and adds `item.Quantity` back to each product's `Stock` before saving!

---

## 5. `ViewData` vs `ViewBag` vs `TempData` (Easy Comparison)

| Feature | `ViewData` | `ViewBag` | `TempData` |
|---|---|---|---|
| **Syntax** | Dictionary: `ViewData["Title"] = "..."` | Dynamic property: `ViewBag.ActiveStatus = status` | Dictionary: `TempData["Success"] = "..."` |
| **Lifespan** | Current request only (Controller -> View, or View -> `_Layout`) | Current request only (wrapper around `ViewData`) | Survives **1 Redirect** (PRG flash messages) |
| **Type Safety** | Needs casting when read | Dynamic (no compile-time checking; cast in Razor) | Needs casting / pattern matching (`is string msg`) |
| **Used in this project for** | Page `<title>` between View and `_Layout.cshtml` | `ActiveStatus`, `NextSteps`, `UsedInOrders` | Green `Success` / red `Error` banners |
