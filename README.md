# .NET & Full-Stack Training Workspace

A structured workspace for learning **C#**, **.NET**, **Data Structures & Collections**, **HTML/JavaScript**, and **ASP.NET Core MVC** (`ShopSphere`).

---

## Quick Navigation

| Document | Purpose |
| :--- | :--- |
| [PRACTICE_LOG.md](./PRACTICE_LOG.md) | Track every practice session, topic, and file in one place |
| [HOW_TO_ADD_SESSION.md](./HOW_TO_ADD_SESSION.md) | Step-by-step guide + templates to add a new practice session |
| [Study_Materials/README.md](./Study_Materials/README.md) | Guide to the C# study PDFs |
| [DotNet_Practice/README.md](./DotNet_Practice/README.md) | Index of all practice programs and how to run them |
| [ShopSphere/README.md](./ShopSphere/README.md) | Setup and overview for the ASP.NET Core MVC project |

---

## Repository Structure

```text
dotnet_training/
├── README.md                              # You are here
├── PRACTICE_LOG.md                        # Session-by-session progress tracker
├── HOW_TO_ADD_SESSION.md                  # Quick guide for adding new practice sessions
├── .gitignore                             # Ignores bin/, obj/, .vs/, and temp files
│
├── Study_Materials/                       # Reference PDFs
│   ├── README.md
│   ├── 1 C# Programming Fundamentals.pdf
│   ├── 2 C# OOPs.pdf
│   └── 3 C# Collection.pdf
│
├── DotNet_Practice/                       # Hands-on practice organized by topic
│   ├── README.md
│   ├── 01_Collections/                    # List, Dictionary, HashSet, Queue, Stack
│   ├── 02_Mini_Projects/                  # Console apps (Employee Management, Shopping Cart)
│   ├── 03_DSA_Problems/                   # Coding problems (Next Largest Element)
│   ├── 04_Web_HTML_JS/                    # HTML & JavaScript DOM/console demos
│   └── _Templates/                        # Copy-paste templates for new sessions
│
└── ShopSphere/                            # ASP.NET Core MVC + EF Core web project
    ├── README.md
    └── ShopSphere.Web/
```

---

## How to Run Code

### 1. Run any C# Practice File (.NET 11 File-Based Run)

This workspace uses **.NET SDK 11**, which supports running standalone `.cs` files directly without creating a `.csproj` for every small exercise:

```powershell
# Example: Run List collection demo
dotnet run DotNet_Practice/01_Collections/List_Collection.cs

# Example: Run Shopping Cart console mini-project
dotnet run DotNet_Practice/02_Mini_Projects/Shopping_Cart_List.cs
```

### 2. Run HTML / JavaScript Demos

Open any `.html` file directly in your browser (or use Live Server in VS Code):

- `DotNet_Practice/04_Web_HTML_JS/javascript_console.html`
- `DotNet_Practice/04_Web_HTML_JS/dom_events_practice/index.html`

### 3. Run the `ShopSphere.Web` ASP.NET Core MVC App

```powershell
cd ShopSphere/ShopSphere.Web
dotnet run
```

See [ShopSphere/README.md](./ShopSphere/README.md) for database connection string and EF Core migration details.

---

## Adding a New Practice Session

1. Copy a starter file from [DotNet_Practice/_Templates/](./DotNet_Practice/_Templates/) into the matching topic folder (or create a new numbered folder like `05_OOPs/`).
2. Run and test your file with `dotnet run <path-to-file.cs>`.
3. Add one line to [PRACTICE_LOG.md](./PRACTICE_LOG.md).

For full instructions, see [HOW_TO_ADD_SESSION.md](./HOW_TO_ADD_SESSION.md).
