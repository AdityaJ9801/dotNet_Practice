# 03 — ViewModels & Data Validation (`ViewModels/`)

> **Goal of this note:** Understand why we don't pass raw database `Models/` directly into every form/screen, and how Data Annotations validate user input automatically.

---

## 1. Why Do We Have `ViewModels/` Separate from `Models/`?

Beginners often ask: *"I already have `Product.cs` in `Models/`. Why create `ProductFormViewModel.cs` in `ViewModels/`?"*

There are **4 big reasons**:

1. **Screen Shape ≠ Database Shape**:
   - The Dashboard needs 4 calculated numbers (`ProductCount`, `OrderCount`, `Revenue`, `LowStockCount`) + 5 `RecentOrders`. There is no "Dashboard" table in SQL Server—that's a **ViewModel** (`DashboardViewModel`).
   - The Place Order screen shows every available product alongside a `Quantity` box (`CreateOrderViewModel` + `OrderLineInput`). That's a form structure, not a DB table.
2. **Security (Over-Posting Protection)**:
   - Suppose `Order` has `Total` and `Status`. If a form bound directly to `Order`, a user using browser DevTools could add `<input name="Total" value="0" />` or `<input name="Status" value="Paid" />` and overwrite fields you didn't want them to edit!
   - By binding to `CreateOrderViewModel` (which only accepts `CustomerId` and `Lines[i].ProductId` + `Lines[i].Quantity`), the server looks up the real prices and computes `Total` safely.
3. **Cleaner Validation**:
   - UI labels (`[Display(Name = "Price (₹)")]`) and friendly validation messages (`"Please enter a product name."`) belong to the UI layer, keeping database entities clean.
4. **Computed UI Helpers**:
   - `ProductFormViewModel` has `public bool IsNew => Id == 0;` so a single Razor view (`Form.cshtml`) can serve **both** Create and Edit!

---

## 2. Your ViewModels Explained

### A. `ViewModels/DashboardViewModel.cs` (Using C# `record`)
```csharp
using OrderManagement.Web.Models;
namespace OrderManagement.Web.ViewModels;

public record DashboardViewModel(
    int ProductCount,
    int OrderCount,
    decimal Revenue,
    int LowStockCount,
    List<Order> RecentOrders);

public record ErrorViewModel(string? RequestId);
```
- **`record` vs `class`**: A C# `record` is a concise, **immutable** data carrier—perfect for read-only screens like the Dashboard or Error page where the view only reads values and never posts a form back.
- Notice `namespace OrderManagement.Web.ViewModels;` uses a **file-scoped namespace** (no `{ }` around the whole file, saving indentation).

### B. `ViewModels/ProductFormViewModel.cs` (Form + Data Annotations)
```csharp
using System.ComponentModel.DataAnnotations;

namespace OrderManagement.Web.ViewModels;

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a product name.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "Name must be 2 to 100 characters.")]
    [Display(Name = "Product name")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 1_000_000,
        ErrorMessage = "Price must be between 1 and 10,00,000.")]
    [Display(Name = "Price (₹)")]
    public decimal Price { get; set; }

    [Range(0, 10_000,
        ErrorMessage = "Stock must be between 0 and 10,000.")]
    [Display(Name = "Units in stock")]
    public int Stock { get; set; }

    public bool IsNew => Id == 0;
}
```
- **Why `class` instead of `record` here?** MVC **Model Binding** on form POSTs creates an empty object (`new ProductFormViewModel()`) and sets each property (`Name = ...`, `Price = ...`). Mutable `class` properties with `{ get; set; }` work seamlessly with MVC Model Binding.
- **Digit separator `_`**: `1_000_000` and `10_000` are normal integers (`1000000` and `10000`); C# lets you use `_` for readability.

### C. `ViewModels/CreateOrderViewModel.cs` (Nested List Form)
```csharp
using System.ComponentModel.DataAnnotations;

namespace OrderManagement.Web.ViewModels;

public class CreateOrderViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Customer number must be 1 or more.")]
    [Display(Name = "Customer number")]
    public int CustomerId { get; set; } = 1;

    public List<OrderLineInput> Lines { get; set; } = new();
}

public class OrderLineInput
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }

    [Range(0, 100, ErrorMessage = "Quantity must be 0 to 100.")]
    public int Quantity { get; set; }
}
```
- **`Lines` (`List<OrderLineInput>`)**: Holds one row per product so the user can enter quantities for multiple products on a single form.
- On POST, MVC automatically reconstructs `model.Lines` from form inputs named `Lines[0].ProductId`, `Lines[0].Quantity`, `Lines[1].ProductId`, etc.!

---

## 3. How Validation Works (Attributes + `ModelState`)

| Attribute | Namespace | Purpose |
|---|---|---|
| `[Required]` | `System.ComponentModel.DataAnnotations` | Field cannot be empty/whitespace. |
| `[StringLength(100, MinimumLength = 2)]` | `System.ComponentModel.DataAnnotations` | Enforces min and max character length. |
| `[Range(min, max)]` | `System.ComponentModel.DataAnnotations` | Enforces numeric bounds. |
| `[Display(Name = "...")]` | `System.ComponentModel.DataAnnotations` | Sets the `<label asp-for="...">` text in Razor views automatically. |

### Two Levels of Validation in Your App
1. **Automatic Attribute Validation (`ModelState.IsValid`)**:
   - Before your Controller `POST` method body even runs, ASP.NET Core binds the form values and checks every `[Required]`, `[Range]`, and `[StringLength]` rule.
   - Any failures are placed inside `ModelState`.
   - Checking `if (!ModelState.IsValid) return View("Form", model);` re-displays the form with error messages next to each invalid field.
2. **Custom Business Validation (`ModelState.AddModelError`)**:
   - Data Annotations can't query SQL Server, so checks like *"Does a product with this name already exist?"* or *"Is there enough stock?"* run inside the Controller:
     ```csharp
     // Field-level error (shows under <span asp-validation-for="Name">)
     ModelState.AddModelError(nameof(model.Name), "A product with this name already exists.");

     // Form-level / general error (shows inside <div asp-validation-summary="ModelOnly">)
     ModelState.AddModelError(string.Empty, "Choose at least one product (quantity 1 or more).");
     ```
