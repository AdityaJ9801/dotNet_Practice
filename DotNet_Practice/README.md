# DotNet Practice Index

Hands-on C#, DSA, and HTML/JavaScript exercises organized by topic.  
Every `.cs` file below can be run directly from the repository root using **.NET 11**:

```powershell
dotnet run <path-to-file.cs>
```

---

## 01 — C# Generic Collections (`01_Collections/`)

Core `System.Collections.Generic` data structures and common methods:

| File | Collection | Concepts Demonstrated | Run Command |
| :--- | :--- | :--- | :--- |
| [List_Collection.cs](./01_Collections/List_Collection.cs) | `List<string>` | `Add`, `Insert`, `Remove`, `RemoveAt`, `AddRange`, `Contains`, `IndexOf`, `Sort`, `Reverse`, `Count` | `dotnet run DotNet_Practice/01_Collections/List_Collection.cs` |
| [Dictionary_Collection.cs](./01_Collections/Dictionary_Collection.cs) | `Dictionary<int, string>` | `Add`, `ContainsKey`, `ContainsValue`, indexer update, `TryGetValue`, `Remove`, `Keys`, `Values` | `dotnet run DotNet_Practice/01_Collections/Dictionary_Collection.cs` |
| [HashSet_Collection.cs](./01_Collections/HashSet_Collection.cs) | `HashSet<T>` | Unique items (duplicate ignored), `Contains`, `Remove`, `UnionWith`, `IntersectWith`, `ExceptWith` | `dotnet run DotNet_Practice/01_Collections/HashSet_Collection.cs` |
| [Queue_Collection.cs](./01_Collections/Queue_Collection.cs) | `Queue<string>` | FIFO operations: `Enqueue`, `Peek`, `Dequeue`, `Contains`, `ToArray`, `CopyTo`, `TrimExcess`, `Clear` | `dotnet run DotNet_Practice/01_Collections/Queue_Collection.cs` |
| [Stack_Collection.cs](./01_Collections/Stack_Collection.cs) | `Stack<string>` | LIFO operations: `Push`, `Peek`, `Pop`, `Contains`, `ToArray`, `TrimExcess` | `dotnet run DotNet_Practice/01_Collections/Stack_Collection.cs` |

---

## 02 — Console Mini-Projects (`02_Mini_Projects/`)

Interactive menu-driven console applications combining OOP classes and collections:

| File | Description | Concepts Demonstrated | Run Command |
| :--- | :--- | :--- | :--- |
| [Employee_Management_Dict.cs](./02_Mini_Projects/Employee_Management_Dict.cs) | Employee CRUD menu | `Dictionary<int, string>`, duplicate ID check, add/search/display/remove loop | `dotnet run DotNet_Practice/02_Mini_Projects/Employee_Management_Dict.cs` |
| [Shopping_Cart_List.cs](./02_Mini_Projects/Shopping_Cart_List.cs) | Online shopping cart & billing | `Product` & `CartItem` classes, `List<T>.Find`, stock tracking, quantity updates, tiered discount invoice | `dotnet run DotNet_Practice/02_Mini_Projects/Shopping_Cart_List.cs` |

---

## 03 — DSA Problems (`03_DSA_Problems/`)

| File | Problem | Approach | Run Command |
| :--- | :--- | :--- | :--- |
| [Next_Largest_Element.cs](./03_DSA_Problems/Next_Largest_Element.cs) | Next Greater Element in an array | Nested loop finding first element greater than `arr[i]` to the right (`-1` if none) | `dotnet run DotNet_Practice/03_DSA_Problems/Next_Largest_Element.cs` |

---

## 04 — Web Basics: HTML & JavaScript (`04_Web_HTML_JS/`)

| File / Folder | Description | Concepts Demonstrated |
| :--- | :--- | :--- |
| [javascript_console.html](./04_Web_HTML_JS/javascript_console.html) | Browser output & console demo | `console.log`, `info`, `warn`, `error`, `alert`, `innerHTML` |
| [dom_events_practice/](./04_Web_HTML_JS/dom_events_practice/) | Interactive DOM & event practice ([index.html](./04_Web_HTML_JS/dom_events_practice/index.html), [script.js](./04_Web_HTML_JS/dom_events_practice/script.js)) | `querySelector`, `getElementById`, live character counter (`keyup`), input validation & styling (`click`) |

---

## Templates (`_Templates/`)

- [Practice_Template.cs](./_Templates/Practice_Template.cs) — Starter `.cs` file for new practice exercises
- [Session_Notes_Template.md](./_Templates/Session_Notes_Template.md) — Optional Markdown note template for documenting learnings

See [HOW_TO_ADD_SESSION.md](../HOW_TO_ADD_SESSION.md) for how to add your next session.
