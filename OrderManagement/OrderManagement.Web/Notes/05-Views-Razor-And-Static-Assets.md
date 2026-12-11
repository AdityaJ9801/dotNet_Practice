# 05 — Razor Views (`Views/`) & Static Assets (`wwwroot/`)

> **Goal of this note:** Understand how Razor (`.cshtml`) turns C# models into HTML, how shared layouts and Tag Helpers work, and what `wwwroot/` is for.

---

## 1. How MVC Finds Your Views

By convention, when a Controller calls `return View(model)`:
- `HomeController.Index()` -> looks for `Views/Home/Index.cshtml`
- `ProductsController.Create()` calling `return View("Form", model)` -> looks for `Views/Products/Form.cshtml`
- If not found in `Views/<ControllerName>/`, MVC checks `Views/Shared/`.

---

## 2. Special Razor Files (`Views/` Root & `Views/Shared/`)

| File | Purpose | Code in Your Project |
|---|---|---|
| `Views/_ViewImports.cshtml` | Runs before every `.cshtml` file to import namespaces & enable Tag Helpers (`asp-*`). | `@using OrderManagement.Web`, `@using OrderManagement.Web.Models`, `@using OrderManagement.Web.ViewModels`, `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` |
| `Views/_ViewStart.cshtml` | Runs before every view to set the default layout frame. | `@{ Layout = "_Layout"; }` |
| `Views/Shared/_Layout.cshtml` | The outer HTML shell (`<html>`, `<head>`, navbar, flash messages, `@RenderBody()`, `<footer>`). | Leading `_` means "helper/layout, not a standalone page". |
| `Views/Shared/_Layout.cshtml.css` | **Scoped CSS** (CSS Isolation) applied automatically to `_Layout.cshtml`. | Built into a bundled stylesheet at compile time. |
| `Views/Shared/_StatusBadge.cshtml` | A **Partial View**—a small reusable HTML snippet rendered via `<partial name="_StatusBadge" model="o.Status" />`. | `@model OrderStatus` -> `<span class="badge @Model.ToString().ToLower()">@Model</span>` |
| `Views/Shared/Error.cshtml` | Friendly error page shown in non-Development mode when an unhandled error occurs. | Receives `ErrorViewModel`. |
| `Views/Shared/_ValidationScriptsPartial.cshtml` | Includes jQuery Validation + Unobtrusive Validation scripts for optional client-side form validation. | Can be included via `@section Scripts` if you want instant browser validation before POST. |

---

## 3. Essential Razor Syntax Used in Your Views

### A. Strongly-Typed Views (`@model` vs `Model`)
```razor
@model DashboardViewModel
...
<p class="num">@Model.ProductCount</p>
```
- **`@model`** (lowercase `m`) at the top declares the **type** the view expects.
- **`Model`** (capital `M`) inside the HTML is the **actual object** passed from the controller.

### B. Code Blocks & Explicit Expressions
```razor
@{
    ViewData["Title"] = "Dashboard";
}

<div class="tile @(Model.LowStockCount > 0 ? "warn" : "")">
    <p class="num">₹@Model.Revenue.ToString("N2")</p>
</div>
```
- **`@{ ... }`**: Multi-line C# block (renders no HTML directly).
- **`@variable`**: Outputs a C# value safely (HTML-encoded to prevent XSS attacks!).
- **`@( ... )`**: Explicit Razor expression—required whenever your C# expression contains spaces, ternary operators (`? :`), or touches surrounding text.
- **`.ToString("N2")`**: Formats numbers with thousands separators and 2 decimal places (`1,234.50`).

### C. Loops (`@foreach` vs Indexed `@for`)
In `Views/Orders/Index.cshtml`, a simple list uses `@foreach`:
```razor
@foreach (var o in Model)
{
    <tr>
        <td><a asp-action="Details" asp-route-id="@o.Id">#@o.Id</a></td>
        <td><partial name="_StatusBadge" model="o.Status" /></td>
    </tr>
}
```

In `Views/Orders/Create.cshtml`, the form **must** use `@for (var i = 0; ...)` instead of `@foreach`:
```razor
@for (var i = 0; i < Model.Lines.Count; i++)
{
    <tr>
        <td>
            @Model.Lines[i].ProductName
            <input type="hidden" asp-for="Lines[i].ProductId" />
        </td>
        <td class="r">
            <input asp-for="Lines[i].Quantity" type="number" min="0" max="100" class="qty" />
            <span asp-validation-for="Lines[i].Quantity" class="error"></span>
        </td>
    </tr>
}
```
- **Why `@for` with index `i`?**
  `asp-for="Lines[i].Quantity"` generates HTML `name="Lines[0].Quantity"`, `name="Lines[1].Quantity"`, etc. When the user submits the form, MVC **Model Binding** reads `[0]`, `[1]` to rebuild `List<OrderLineInput> Lines` in the exact right order!

---

## 4. Tag Helpers (`asp-*` Attributes)

Enabled globally in `_ViewImports.cshtml`, Tag Helpers look like HTML attributes but run on the server to generate clean HTML:

| Tag Helper | Example in Your Project | What HTML It Generates |
|---|---|---|
| `asp-controller` + `asp-action` | `<a asp-controller="Products" asp-action="Index">` | `<a href="/Products">` (updates automatically if routing changes!) |
| `asp-route-id` | `<a asp-action="Details" asp-route-id="@o.Id">` | `<a href="/Orders/Details/7">` (`id` matches `{id?}` in route) |
| `asp-route-status` | `<a asp-action="Index" asp-route-status="@s">` | `<a href="/Orders?status=Paid">` (not in route template -> becomes query string!) |
| `<form method="post" asp-action="Create">` | Used in `Form.cshtml`, `Create.cshtml`, `Delete.cshtml` | Adds `action="/Products/Create"` **AND** automatically inserts `<input name="__RequestVerificationToken" type="hidden" ... />` for `[ValidateAntiForgeryToken]`. |
| `<label asp-for="Name">` | `Views/Products/Form.cshtml` | Reads `[Display(Name = "Product name")]` from ViewModel -> `<label for="Name">Product name</label>` |
| `<input asp-for="Name" />` | `Views/Products/Form.cshtml` | Sets `id="Name"`, `name="Name"`, and `value="..."` (preserves user input if validation fails!). |
| `<span asp-validation-for="Name">` | `Views/Products/Form.cshtml` | Displays the `ModelState` error message for `Name` if invalid. |
| `<div asp-validation-summary="ModelOnly">` | `Views/Products/Form.cshtml` & `Orders/Create.cshtml` | Displays general errors (`key = string.Empty`), while per-field errors stay next to their inputs. |
| `asp-append-version="true"` | `<link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />` | Adds `?v=<filehash>` so browsers never serve stale cached CSS after you edit `site.css`. |

### Multi-Button Form Trick (`Views/Orders/Details.cshtml`)
```razor
<form method="post" asp-action="UpdateStatus" asp-route-id="@Model.Id" class="buttons">
    @foreach (var s in next)
    {
        <button type="submit" name="newStatus" value="@s"
                class="btn @(s == OrderStatus.Cancelled ? "danger" : "")">
            Mark as @s
        </button>
    }
</form>
```
- One `<form>` has multiple `<button type="submit" name="newStatus" value="@s">`.
- Only the clicked button's `name`/`value` is sent in the POST body, binding directly to `UpdateStatus(int id, OrderStatus newStatus)`!

---

## 5. `wwwroot/` — Static Web Root

- **Only** files inside `wwwroot/` can be requested directly by a browser URL (e.g., `~/css/site.css` maps to `/css/site.css`).
- C# code (`Controllers/`, `Models/`, `appsettings.json`) sits *outside* `wwwroot/` so visitors can never download your source code or database credentials.
- Inside `wwwroot/`:
  - `css/site.css` — Your custom styles (layout, grid tables, status badges, flash banners).
  - `js/site.js` — Custom JavaScript (your app currently works with pure server-side HTML forms without custom JS!).
  - `lib/` — Client-side libraries included by the ASP.NET Core template (`bootstrap`, `jquery`, `jquery-validation`).

---

## 6. Clean-up Note: Unused `.cshtml.cs` Files

You might notice 4 `.cshtml.cs` files inside `Views/`:
- `Views/Orders/Index.cshtml.cs`
- `Views/Products/Form.cshtml.cs`
- `Views/Products/Index.cshtml.cs`
- `Views/Shared/_StatusBadge.cshtml.cs`

These contain empty `PageModel` stubs (from accidentally adding a **Razor Page** item instead of a **Razor View** item in Visual Studio). Because your project uses **MVC Controllers** (`AddControllersWithViews()` + `MapControllerRoute`), those `PageModel` classes are unused and can safely be deleted whenever you want to keep `Views/` tidy.
