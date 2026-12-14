# Employee Management System

A full-stack web application built with **ASP.NET Core MVC (.NET 10.0)**, **Entity Framework Core**, and **SQL Server** to manage employee records, department assignments, and user profiles efficiently.

## 🚀 Key Features

* **Authentication & User Profiles:** Secure user login system (`LoginViewModel`) and personal profile management (`PersonalProfile`).
* **Employee Management (CRUD):** Create, read, update, and delete employee details seamlessly.
* **Department Management:** Organize and assign employees across different departments.
* **Search & Pagination:** Built-in pagination support using `X.PagedList.Mvc.Core` for smooth navigation through large employee lists.
* **Database Migrations:** Structured database schema management using Entity Framework Core Code-First migrations.
* **Containerization Ready:** Includes a multi-stage `Dockerfile` for lightweight deployment.

## 🛠️ Tech Stack

* **Framework:** ASP.NET Core MVC (.NET 10.0)
* **Language:** C#
* **ORM:** Entity Framework Core (`Microsoft.EntityFrameworkCore.SqlServer`)
* **Database:** Microsoft SQL Server
* **Frontend:** Razor Views (`.cshtml`), HTML5, CSS3, Bootstrap
* **Pagination:** X.PagedList.Mvc.Core
* **Containerization:** Docker

## 📂 Project Structure

```text
EmployeeManagementSystem/
├── Controllers/       # Handles HTTP requests and business logic
├── Data/              # Application DbContext and database configuration
├── Migrations/        # EF Core database migrations
├── Models/            # Entities (Employee, Department, User) & ViewModels
├── Views/             # Razor UI templates
├── wwwroot/           # Static files (CSS, JS, Images)
├── appsettings.json   # Database connection strings and app settings
├── Dockerfile         # Multi-stage Docker configuration
└── Program.cs         # Application startup and middleware pipeline
```

## ⚙️ How to Run Locally

1. **Clone the repository:**
   ```bash
   git clone https://github.com/Sonamkhan10/EmployeeManagementSystem.git

   cd EmployeeManagementSystem
   ```

2. **Configure the Database:**
   * Open `appsettings.json` and update the `DefaultConnection` string with your local SQL Server instance name.

3. **Apply Migrations:**
   * Open Package Manager Console in Visual Studio and run:
     ```powershell
     Update-Database
     ```

4. **Run the Application:**
   * Press `F5` or click **Run** in Visual Studio to launch the application in your browser.
