# TaskManager API

ASP.NET Core Web API for task and project management built with Clean Architecture.

## 📋 Features

- **Project Management**: Create, read, update, delete projects
- **Task Management**: Manage tasks with status, priority, and assignments
- **Employee Management**: Track employees and their assignments
- **Role-Based Access Control**: Three roles (Admin, Project Manager, Employee)
- **Clean Architecture**: Domain, Application, Infrastructure, API layers
- **Entity Framework Core**: Code-first approach with PostgreSQL
- **RESTful API**: Standard HTTP methods and status codes

## 🏗️ Architecture
```
TaskManager/
├── Domain/ # Entities, Enums, Interfaces
├── Application/ # DTOs, Services, Interfaces
├── Infrastructure/ # DbContext, Repositories, Migrations
└── TaskManager.API/ # Controllers, Program.cs
```
## 🚀 Getting Started

### Prerequisites
- .NET 9.0 SDK
- PostgreSQL database

### Installation

1. Clone the repository:
```bash
git clone https://github.com/ArkturQI/TaskManager.git
cd TaskManager
```
2. Update connection string in appsettings.json:
```bash
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=TaskManagerDb;Username=postgres;Password=yourpassword"
}
```
3. migrations:
```bash
dotnet ef database update
```
4. Run:
```bash
dotnet run --project TaskManager.API
```

## 🔧 Technologies

- ASP.NET Core 9.0
- Entity Framework Core 9.0.4
- Entity Framework Core Design 9.0.4
- Entity Framework Core Tools 9.0.4
- Npgsql.EntityFrameworkCore.PostgreSQL 9.0.4
- Swashbuckle.AspNetCore (Swagger)
