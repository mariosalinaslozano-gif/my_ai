# MyAI - ASP.NET Core Project

A personal AI project built with ASP.NET Core, MySQL, JavaScript, and Bootstrap.

## Technologies

- ASP.NET Core 8.0
- MySQL with Entity Framework Core
- Bootstrap 5.3
- JavaScript

## Setup

1. Install .NET 8.0 SDK
2. Install MySQL Server
3. Update connection string in `appsettings.json`
4. Restore packages:
   ```bash
   dotnet restore
   ```
5. Run the application:
   ```bash
   dotnet run
   ```

## Project Structure

- `Controllers/` - MVC Controllers
- `Views/` - Razor Views
- `Models/` - Data Models
- `Data/` - Entity Framework DbContext
- `wwwroot/` - Static files (CSS, JS, images)