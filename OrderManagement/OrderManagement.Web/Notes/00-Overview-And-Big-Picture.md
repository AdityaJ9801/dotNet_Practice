# 00 — Big Picture, Project Type & Directory Structure

> **Goal of this note:** Help you remember *what* you built, *why* every folder exists, and *how* a request travels through your ASP.NET Core MVC app.

---

## 1. What Kind of Project Is This?

Your project (`OrderManagement.Web`) is an **ASP.NET Core MVC Web Application** built as a **Simple Monolith**.

- **ASP.NET Core** — Microsoft's modern, cross-platform web framework on **.NET (`net11.0`)**.
- **MVC (Model – View – Controller)** — A classic architectural pattern where the **server** renders complete HTML pages and sends them to the browser (no separate React/Angular frontend or REST API needed).
- **Simple Monolith** — Everything (UI Views, business logic in Controllers, database Models, and EF Core database access) lives cleanly inside **one project** (`OrderManagement.Web.csproj`) and runs as **one app**.
- **Database** — **SQL Server** (`SQLEXPRESS`) accessed through **Entity Framework Core (EF Core)** using the **Code-First** approach (you write C# classes, and EF Core generates database tables via Migrations).

---

## 2. How MVC Works (The Request Lifecycle)

Whenever you click a link or submit a form in the browser, the app follows this exact loop:

```text
1. Browser sends HTTP request (e.g. GET /Products/Edit/3  or  POST /Orders/Create)
        │
        ▼
2. Program.cs Middleware Pipeline & Routing
   Matches URL against "{controller=Home}/{action=Index}/{id?}"
        │
        ▼
3. Controller (Controllers/ProductsController.cs)
   Receives request + bound form/route data.
   Calls AppDbContext (EF Core) to read/write SQL Server.
   Prepares a Model or ViewModel.
        │
        ├──► (On GET or validation error) returns View(model)
        │           │
        │           ▼
        │    4. Razor View (Views/Products/Form.cshtml + _Layout.cshtml)
        │       Combines C# @model data with HTML -> produces pure HTML.
        │
        └──► (On successful POST) saves to DB, sets TempData["Success"],
             and returns RedirectToAction(...)  [Post-Redirect-Get pattern]
        │
        ▼
5. Browser receives final HTML page!
```

### Why Use MVC Instead of Putting Everything in One File?
- **Separation of Concerns**:
  - **Models / Data** care only about database tables and business entities.
  - **Controllers** care about handling HTTP requests, validation, and deciding what to do next.
  - **ViewModels** shape data specifically for forms and screens (without exposing database internals).
  - **Views** care *only* about displaying HTML—they never talk directly to the database.

---

## 3. Complete Directory & File Map

Here is every directory and root file in `OrderManagement.Web`, what it does, and **why** it is there:

```text
OrderManagement.Web/
│
├── OrderManagement.Web.slnx       # Solution file (groups projects for Visual Studio / dotnet CLI)
├── OrderManagement.Web.csproj     # Project manifest: .NET version, compiler rules, NuGet packages
├── Program.cs                     # App entry point: registers services (DI) & HTTP pipeline
├── appsettings.json               # Main configuration (SQL Server connection string, logging)
├── appsettings.Development.json   # Overrides appsettings.json when running in Development mode
│
├── Properties/
│   └── launchSettings.json        # Local dev launch profiles (HTTP/HTTPS ports, launchBrowser, env vars)
│
├── Models/                        # Database entity classes & enums (1 class ≈ 1 DB table)
│   ├── Product.cs                 # Product table (Id, Name, Price, Stock)
│   ├── Order.cs                   # Order table (Id, CustomerId, Status, Total, CreatedAt, Items)
│   ├── OrderItem.cs               # OrderItem table (snapshot of ordered product, qty, price)
│   └── OrderStatus.cs             # Enum: Pending, Paid, Shipped, Delivered, Cancelled
│
├── Data/                          # Database connection & table configuration
│   └── AppDbContext.cs            # EF Core DbContext: DbSets, column rules, relationships, seed data
│
├── Migrations/                    # Auto-generated C# snapshots of database schema changes
│   ├── 20261211064951_InitialCreate.cs           # SQL-equivalent Up() / Down() table instructions
│   ├── 20261211064951_InitialCreate.Designer.cs  # EF metadata for this migration
│   └── AppDbContextModelSnapshot.cs              # Current full schema snapshot used by EF Core
│
├── ViewModels/                    # Screen-specific data classes + validation attributes
│   ├── DashboardViewModel.cs      # Dashboard metrics + error model (C# records)
│   ├── ProductFormViewModel.cs    # Create/Edit product form fields + [Required]/[Range] rules
│   └── CreateOrderViewModel.cs    # Place-order form + OrderLineInput rows
│
├── Controllers/                   # Request handlers (Brain of the app)
│   ├── HomeController.cs          # Dashboard (/), Privacy, Error page
│   ├── ProductsController.cs      # Product CRUD (List, Create, Edit, Delete)
│   └── OrdersController.cs        # Order List + status filter, Details, Create order, Status updates
│
├── Views/                         # Razor (.cshtml) UI templates (HTML + C#)
│   ├── _ViewImports.cshtml        # Global @using namespaces & @addTagHelper for all views
│   ├── _ViewStart.cshtml          # Sets default Layout = "_Layout" for every view
│   ├── Home/                      # Views matching HomeController
│   ├── Products/                  # Views matching ProductsController
│   ├── Orders/                    # Views matching OrdersController
│   └── Shared/                    # Reusable layout, partials (_StatusBadge), Error, validation scripts
│
├── wwwroot/                       # Static files served directly to the browser (no C# compilation)
│   ├── css/site.css               # Custom styling for your app
│   ├── js/site.js                 # Custom JavaScript
│   ├── favicon.ico                # Browser tab icon
│   └── lib/                       # Third-party client libraries (Bootstrap, jQuery, validation)
│
├── bin/  &  obj/                  # Auto-generated build outputs (never edit manually; git-ignored)
└── Notes/                         # These study notes!
```

---

## 4. Quick "Where Do I Put It?" Rule of Thumb

| What are you adding? | Where does it go? | Why? |
|---|---|---|
| A new database table / column | `Models/` + register `DbSet<>` in `Data/AppDbContext.cs` + run migration | Keeps DB schema clean and tracked in `Migrations/`. |
| A form with validation rules | `ViewModels/` | Keeps UI validation separate from DB entities and prevents over-posting. |
| A new page URL / button action | `Controllers/` | MVC routes URLs to Controller methods (`Actions`). |
| HTML for a page | `Views/<ControllerName>/<ActionName>.cshtml` | MVC automatically finds views by matching controller & action names. |
| Reusable UI snippet (badge, menu) | `Views/Shared/_Name.cshtml` | Leading `_` marks a partial/layout shared across controllers. |
| CSS, JS, images, logos | `wwwroot/` | Only files inside `wwwroot` are publicly downloadable by browsers. |
| Connection strings / API keys | `appsettings.json` | Keeps environment config out of C# code. |
