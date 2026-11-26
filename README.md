# 🔐 Employee & Department Management — Lab 5 (ASP.NET Core MVC + Identity)

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-8-512BD4?logo=dotnet&logoColor=white)
![Identity](https://img.shields.io/badge/ASP.NET%20Core-Identity-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)

The most complete version of my Employee & Department management app from the ITI .NET labs. It adds **real authentication with ASP.NET Core Identity** on top of the CRUD, validation, middleware, cookies, sessions and dashboard from the earlier labs.

> 📌 Versions: [EmployeeDep](https://github.com/asmaa-mostafa25/EmployeeDep) (Lab 3: CRUD + validation) → [EmployeeITI](https://github.com/asmaa-mostafa25/EmployeeITI) (Lab 4: middleware, cookies, sessions) → **this repo (Lab 5: Identity)**

## ✨ Features

### 🔐 Authentication (new in Lab 5)
- Register, login and logout with **ASP.NET Core Identity** (`UserManager`, `SignInManager`, custom `ApplicationUser`)
- Identity tables stored in SQL Server through EF Core (`IdentityDbContext`)
- "Last login date" remembered in a cookie

### 🧩 Custom middleware
- **Request logging** — method, path and time of each request
- **Request counter** — total requests since the app started
- **Response timer** — how long each request takes
- **Maintenance mode** — returns a friendly message while maintenance is on

### 🍪 Cookies & sessions
- Session state for recently visited and last visited departments
- Cookies remember the employee search text, page size (5/10/20) and last login date
- Employee **search with pagination**

### 📋 Employees & departments
- Full CRUD with EF Core, ViewModels and Data Annotations
- Custom validation attributes: `NoNumbers`, `SalaryAgeValidation`, `UniqueDepartmentName`
- Statistics **dashboard**

## 🛠️ Tech stack

`.NET 8` · `ASP.NET Core MVC` · `ASP.NET Core Identity` · `EF Core 8` · `SQL Server` · `Razor` · `Bootstrap`

## 🚀 Run it

1. Set `ConnectionStrings:DefaultConnection` in `appsettings.json` to your SQL Server.
2. Create the database (including the Identity tables):
   ```bash
   dotnet ef database update
   ```
3. `dotnet run`, then register a new account.

---
Made by **Asmaa Mostafa** · [GitHub](https://github.com/asmaa-mostafa25) · [LinkedIn](https://linkedin.com/in/asmaa-alnager)
