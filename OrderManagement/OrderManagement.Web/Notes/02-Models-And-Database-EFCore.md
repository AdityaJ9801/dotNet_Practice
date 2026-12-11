# 02 — Models, EF Core (`Data/`) & Migrations

> **Goal of this note:** Understand how C# classes become SQL Server tables, how relationships and constraints work, and why EF Core Migrations exist.

---

## 1. The `Models/` Directory (Domain Entities)

In Entity Framework Core (**Code-First**), each class in `Models/` represents a table in SQL Server, and each property represents a column.

### `Models/Product.cs`
```csharp
namespace OrderManagement.Web.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
```
- **`Id`**: By EF Core convention, a property named `Id` (or `<ClassName>Id`) automatically becomes the **Primary Key** with SQL Server `IDENTITY(1, 1)` auto-increment.
- **`= string.Empty;`**: Required because `<Nullable>enable</Nullable>` is turned on in `.csproj`. It guarantees `Name` starts non-null.
- **`decimal Price`**: Always use `decimal` (not `double` or `float`) for money in C# so rounding errors never happen.

### `Models/OrderStatus.cs` (Enum)
```csharp
namespace OrderManagement.Web.Models
{
    public enum OrderStatus
    {
        Pending = 0,
        Paid = 1,
        Shipped = 2,
        Delivered = 3,
        Cancelled = 4
    }
}
```
- An **`enum`** restricts status to fixed, typo-proof values instead of arbitrary strings.
- In SQL Server, EF Core stores this as an `int` (`0` to `4`). In C# and Razor views, you work with readable names like `OrderStatus.Paid`.

### `Models/Order.cs`
```csharp
namespace OrderManagement.Web.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal Total { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<OrderItem> Items { get; set; } = new();
    }
}
```
- **`Status = OrderStatus.Pending`**: Default status for newly created orders.
- **`CreatedAt = DateTime.UtcNow`**: Always store timestamps in **UTC** in the database, then convert to local time when displaying in Razor (`@o.CreatedAt.ToLocalTime()`).
- **`List<OrderItem> Items`**: **Navigation Property** representing the **1-to-Many** relationship (one `Order` has many `OrderItem` rows). Initializing `= new()` prevents null reference errors when calling `order.Items.Add(...)`.

### `Models/OrderItem.cs` (Important Design Pattern: Snapshot!)
```csharp
namespace OrderManagement.Web.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }
}
```
- **`OrderId` + `Order? Order`**: Foreign Key (`OrderId`) plus navigation reference back to the parent `Order`.
- **Why copy `ProductName` and `UnitPrice` into `OrderItem` (Snapshot pattern)?**
  1. If a product's price changes next month, past orders must still show the price the customer *actually paid*.
  2. If a product is later deleted (`ProductsController.DeleteConfirmed`), old orders still display the product name and price cleanly! (Notice there is intentionally *no* foreign key constraint from `OrderItem.ProductId` to `Product`, so deleting a product doesn't break order history.)
- **`public decimal LineTotal => UnitPrice * Quantity;`**: An **expression-bodied read-only property** (computed in C#). Because it has no `set` and is explicitly ignored in `AppDbContext`, it is **not** created as a SQL column.

---

## 2. The `Data/` Directory: `AppDbContext.cs`

`AppDbContext` is the **bridge** between your C# objects and SQL Server. It inherits from EF Core's `DbContext`.

```csharp
using Microsoft.EntityFrameworkCore;
using OrderManagement.Web.Models;

namespace OrderManagement.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
            modelBuilder.Entity<Order>().Property(o => o.Total).HasPrecision(18, 2);
            modelBuilder.Entity<OrderItem>().Property(i => i.UnitPrice).HasPrecision(18, 2);
            modelBuilder.Entity<Product>().Property(p => p.Name).HasPrecision(18, 2);

            modelBuilder.Entity<Product>().HasIndex(p => p.Name).IsUnique();
            modelBuilder.Entity<OrderItem>().Ignore(i => i.LineTotal);

            modelBuilder.Entity<Order>()
                .HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Price = 55000m, Stock = 10 },
                new Product { Id = 2, Name = "Mouse", Price = 500m, Stock = 50 },
                new Product { Id = 3, Name = "Keyboard", Price = 1200m, Stock = 25 },
                new Product { Id = 4, Name = "Monitor", Price = 15000m, Stock = 8 }
            );
        }
    }
}
```

### Line-by-Line Explanation of `AppDbContext`

| Code | What it does | Why it is needed |
|---|---|---|
| `AppDbContext(DbContextOptions<AppDbContext> options)` | Constructor receiving connection string & SQL Server provider config from `Program.cs`. | Lets Dependency Injection configure SQL Server without hardcoding connection strings inside `Data/`. |
| `DbSet<Product> Products => Set<Product>();` | Exposes the `Products` table for LINQ queries (`_db.Products.ToListAsync()`). | Using `=> Set<T>()` avoids nullable compiler warnings about uninitialized properties. |
| `.HasPrecision(18, 2)` | Sets SQL column type to `decimal(18, 2)` (18 total digits, 2 after decimal). | SQL Server requires explicit precision for `decimal` money columns to avoid truncation warnings. |
| `.HasIndex(p => p.Name).IsUnique()` | Creates a `UNIQUE` index on `Product.Name`. | Enforces at the **database level** that two products cannot share the exact same name (in addition to controller checks). |
| `.Ignore(i => i.LineTotal)` | Tells EF Core to skip `LineTotal` when generating columns. | It's calculated in C# (`UnitPrice * Quantity`), so no DB column is needed. |
| `.HasMany(o => o.Items).WithOne(i => i.Order).HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade)` | Configures the 1-to-Many relationship & Cascade Delete. | Deleting an `Order` automatically deletes all of its `OrderItem` rows in SQL Server. |
| `.HasData(...)` | **Data Seeding**: inserts 4 starter products inside the migration (`InitialCreate.cs`). | Gives you ready-to-use sample products immediately when the DB is created (`55000m` uses the `m` suffix for `decimal` literals). |

> **Spot the small typo in your current code (good to know!):**
> Line 25 has `modelBuilder.Entity<Product>().Property(p => p.Name).HasPrecision(18, 2);`. `Name` is a `string` (`nvarchar(450)` because of `HasIndex`), not a `decimal`, so `HasPrecision` isn't needed on `Name` (you probably meant `.HasMaxLength(100)` or left it from copy-pasting `Price`). Keep that in mind for future projects!

---

## 3. The `Migrations/` Directory

When you change C# models (`Models/`) or `AppDbContext`, SQL Server doesn't automatically update its tables. **Migrations** track every schema change as versioned C# files.

### Files inside `Migrations/`
1. **`20261211064951_InitialCreate.cs`**:
   - **`Up(MigrationBuilder migrationBuilder)`**: Instructions to apply this change (`CreateTable("Orders")`, `CreateTable("Products")`, `CreateTable("OrderItems")`, `InsertData(...)` seed rows, `CreateIndex(...)`).
   - **`Down(MigrationBuilder migrationBuilder)`**: Instructions to undo/rollback this change (`DropTable(...)`).
2. **`20261211064951_InitialCreate.Designer.cs`**: Auto-generated metadata snapshot for that specific migration point in time.
3. **`AppDbContextModelSnapshot.cs`**: Represents the **latest** state of your entire database model. Next time you add a migration, EF Core compares your current `Models/` against `AppDbContextModelSnapshot.cs` to compute the diff!

### How Migrations Work in Workflow
```text
1. Edit a Model (e.g., add a "Description" property to Product.cs)
2. Run: dotnet ef migrations add AddProductDescription
3. Inspect the new Migration .cs file to verify Up() / Down()
4. Run: dotnet ef database update
   (Or in this project, just start the app — Program.cs calls db.Database.Migrate()!)
```

> **Important rule:** Never manually edit `AppDbContextModelSnapshot.cs` or `.Designer.cs`. Always use `dotnet ef migrations ...` commands.
