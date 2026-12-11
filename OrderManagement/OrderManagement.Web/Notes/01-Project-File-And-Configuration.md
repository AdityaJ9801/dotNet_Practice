# 01 — Project File, Properties, Configuration & `Program.cs`

> **Goal of this note:** Understand the root files that configure .NET, NuGet packages, local URLs, database connection strings, and startup middleware.

---

## 1. The Solution File: `OrderManagement.Web.slnx`

A **Solution** is a container that groups one or more `.csproj` projects together (for example, later you might add a unit-test project or a class library to the same solution).
- `.slnx` is the modern, simplified XML solution format in newer .NET tooling (replacing the older verbose `.sln` format).

```xml
<Solution>
  <Project Path="OrderManagement.Web.csproj" />
</Solution>
```

---

## 2. The Project File: `OrderManagement.Web.csproj`

This XML file tells MSBuild / the `dotnet` CLI **what type of app this is**, **which .NET version it targets**, **which compiler features are enabled**, and **which NuGet packages it depends on**.

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.16" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.16">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.16" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="10.0.16">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
  </ItemGroup>

  <ItemGroup>
    <Folder Include="Migrations\" />
  </ItemGroup>

</Project>
```

### Key Properties Explained

| Property / Element | What it means | Why it matters |
|---|---|---|
| `Sdk="Microsoft.NET.Sdk.Web"` | Project Type = **Web App** (ASP.NET Core). | Automatically includes Kestrel web server, MVC, Razor compilation, and `wwwroot` static file handling (unlike `Microsoft.NET.Sdk` which is for console apps/libraries). |
| `<TargetFramework>net11.0</TargetFramework>` | Compiles and runs against **.NET 11**. | Determines which C# language version and .NET runtime APIs are available. |
| `<Nullable>enable</Nullable>` | Enables **Nullable Reference Types**. | Compiler warns you if a `string` or `Order` could unexpectedly be `null` (forces you to write `Order?` when null is allowed, preventing `NullReferenceException`). |
| `<ImplicitUsings>enable</ImplicitUsings>` | Automatically imports common namespaces (`System`, `System.Linq`, `Microsoft.AspNetCore.Builder`, etc.). | Keeps your `.cs` files clean without 15 `using` lines at the top of every file. |
| `<PackageReference ... />` | External **NuGet** libraries installed into the project. | Here you added EF Core + SQL Server provider + Design/Tools for creating and applying Migrations. |
| `<PrivateAssets>all</PrivateAssets>` | Marks `.Design` and `.Tools` as build/dev-time only. | Prevents design-time migration tooling from being treated as a runtime dependency if another project references this one. |

> **Note on `OrderManagement.Web.csproj.user`:** Visual Studio creates `.csproj.user` to store personal IDE preferences (like selected debug profile). You don't write code in it, and it usually isn't committed to Git.

---

## 3. Launch Profiles: `Properties/launchSettings.json`

`Properties/` holds settings used **only on your local development machine** when you press F5 in Visual Studio or run `dotnet run`. It is **not** deployed to production.

```json
{
  "$schema": "https://json.schemastore.org/launchsettings.json",
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "http://localhost:5094",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    },
    "https": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "https://localhost:7072;http://localhost:5094",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

### Property Breakdown
- **`profiles`**: Named ways to start the app (`dotnet run --launch-profile https` or picking `http`/`https` in Visual Studio).
- **`commandName: "Project"`**: Runs the built-in **Kestrel** web server directly (as opposed to IIS Express).
- **`launchBrowser: true`**: Automatically opens your default browser when the server starts.
- **`applicationUrl`**: Which local ports Kestrel listens on (`https://localhost:7072` and `http://localhost:5094`).
- **`ASPNETCORE_ENVIRONMENT: "Development"`**: Tells ASP.NET Core you are developing locally. This causes it to load `appsettings.Development.json` and show detailed error pages instead of the generic `/Home/Error` page.

---

## 4. App Configuration: `appsettings.json` & `appsettings.Development.json`

ASP.NET Core reads configuration from JSON files in layered order:
1. `appsettings.json` (base settings for all environments)
2. `appsettings.{Environment}.json` (overrides matching keys when `ASPNETCORE_ENVIRONMENT` matches, e.g., `Development`)

### `appsettings.json`
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "Default": "Server=localhost\\SQLEXPRESS;Database=OrderManagement;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "AllowedHosts": "*"
}
```

- **`Logging.LogLevel`**: Controls console/log verbosity. `"Default": "Information"` logs normal app events (like SQL queries EF runs), while `"Microsoft.AspNetCore": "Warning"` keeps framework noise quiet unless there's a warning/error.
- **`ConnectionStrings.Default`**: Tells SQL Server **where** your database lives:
  - `Server=localhost\SQLEXPRESS`: Local SQL Server Express instance (`\\` escapes the backslash in JSON).
  - `Database=OrderManagement`: Database name.
  - `Trusted_Connection=True`: Uses your Windows login instead of a username/password.
  - `TrustServerCertificate=True`: Trusts local dev SSL certificate so SQL Server connections don't fail locally.
- **`AllowedHosts: "*"`**: Security filter for the HTTP `Host` header (`*` allows any host during learning/dev; restrict to your domain in production).

---

## 5. The Entry Point: `Program.cs`

`Program.cs` uses **top-level statements** (no `class Program` or `Main()` boilerplate needed). It has **two main phases**:
1. **Phase 1 (`builder`)**: Register services into the **Dependency Injection (DI) Container**.
2. **Phase 2 (`app`)**: Configure the **HTTP Request Pipeline (Middleware)** and start listening.

```csharp
using Microsoft.EntityFrameworkCore;
using OrderManagement.Web.Data;

var builder = WebApplication.CreateBuilder(args);

// --- PHASE 1: Register Services (Dependency Injection) ---
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Default")
        ?? throw new InvalidOperationException(
            "Connection String 'Default' is missing in appsettings.json.")
    ));

var app = builder.Build();

// --- STARTUP TASK: Auto-apply pending EF Core Migrations ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// --- PHASE 2: HTTP Middleware Pipeline (Order matters!) ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
```

### Why Each Part of `Program.cs` Matters
1. **`AddControllersWithViews()`**: Enables the MVC pattern (Controllers + Razor `.cshtml` Views). (If you were building an API-only backend without HTML views, you'd call `AddControllers()` instead.)
2. **`AddDbContext<AppDbContext>(...)`**: Registers `AppDbContext` as a **Scoped** service (one fresh DB context per HTTP request). Whenever a Controller asks for `AppDbContext db` in its constructor, DI creates and injects it automatically!
3. **`?? throw new InvalidOperationException(...)`**: Fail-fast check—if `"Default"` is missing from `appsettings.json`, the app stops immediately with a clear message.
4. **`using (var scope = app.Services.CreateScope()) { db.Database.Migrate(); }`**:
   - Because `AppDbContext` is a *Scoped* service, you cannot resolve it directly from `app.Services` without creating a temporary `scope`.
   - `db.Database.Migrate()` automatically creates the `OrderManagement` database and applies any unapplied migrations on startup (great for mini-projects so teammates don't have to remember `dotnet ef database update` manually!).
5. **Middleware Pipeline Order**:
   - `UseExceptionHandler("/Home/Error")` & `UseHsts()`: Only enabled in non-Development (`!app.Environment.IsDevelopment()`), so in Development you still get the detailed Developer Exception Page.
   - `UseHttpsRedirection()`: Redirects `http://` requests to `https://`.
   - `UseRouting()`: Inspects the incoming URL and matches it to a route.
   - `UseAuthorization()`: Checks `[Authorize]` rules (placed *after* `UseRouting` and *before* endpoint mapping).
   - `MapStaticAssets()` + `.WithStaticAssets()`: .NET 9+ optimized static asset serving (`wwwroot/` files with compression and fingerprinting).
   - `MapControllerRoute(pattern: "{controller=Home}/{action=Index}/{id?}")`:
     - Default URL rules!
     - Visiting `/` → `HomeController.Index()`
     - Visiting `/Products` → `ProductsController.Index()`
     - Visiting `/Products/Edit/3` → `ProductsController.Edit(3)` (`id?` means `id` is optional).
6. **`app.Run()`**: Starts the Kestrel server and blocks until the app is shut down.
