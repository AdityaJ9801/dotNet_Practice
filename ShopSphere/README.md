# ShopSphere (`ShopSphere.Web`)

An **ASP.NET Core MVC** web application built on **.NET 11 (`net11.0`)** with **Entity Framework Core (`10.0.15`)** and **SQL Server**.

---

## Project Structure

```text
ShopSphere/
├── README.md
└── ShopSphere.Web/
    ├── ShopSphere.Web.csproj          # Targets net11.0 + EF Core SqlServer/Tools/Design
    ├── ShopSphere.Web.slnx            # Solution file
    ├── Program.cs                     # DI registration, DbContext, MVC routing
    ├── appsettings.json               # SQL Server connection string ("DefaultConnection")
    ├── Controllers/
    │   ├── HomeController.cs          # Index, About, Contact, Privacy actions
    │   └── ProductController.cs       # Product listing (currently in-memory sample list)
    ├── Models/
    │   ├── clsUser.cs                 # User entity (UserId, Name, Password, Email)
    │   ├── Product.cs                 # Product model (Id, Name, Price, Description, ImageUrl)
    │   └── ErrorViewModel.cs
    ├── Data/
    │   └── AppDbContext.cs            # DbSet<clsUser> tblUsers
    ├── Migrations/
    │   └── 20261207061024_InitialCreate.cs
    └── Views/
        ├── Home/                      # Index, About, Contact, Home, Privacy
        └── Shared/                    # _Layout.cshtml, Error.cshtml
```

---

## Configuration

The default connection string in [appsettings.json](./ShopSphere.Web/appsettings.json) points to local SQL Server Express:

```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=Demo;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=True;TrustServerCertificate=True"
```

---

## Useful Commands

Run all commands inside `ShopSphere/ShopSphere.Web`:

```powershell
cd ShopSphere/ShopSphere.Web

# Build the project
dotnet build

# Apply EF Core migrations to the database
dotnet ef database update

# Run the web application (HTTP: http://localhost:5033 | HTTPS: https://localhost:7052)
dotnet run
```
