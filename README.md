# Nyomtatvanyok – Digital Form Management System

A university web application for creating, submitting, signing and reviewing digital forms. Built with C# and Blazor using a layered architecture. The application interface is in Hungarian.

## Features

- User registration and authentication with ASP.NET Core Identity
- Admin and User roles
- Dynamic form templates and template versioning
- Form submission, field validation and signature workflows
- Administrative review and statistics
- Automated tests with MSTest

## Technology stack

C#, .NET 10, Blazor (Interactive Server), ASP.NET Core Identity, Entity Framework Core, SQL Server LocalDB, Bootstrap, MSTest.

## Architecture

| Project | Responsibility |
| --- | --- |
| Nyomtatvanyok.Data | Entities, database context and migrations |
| Nyomtatvanyok.Logic | Business services, interfaces and validation |
| Nyomtatvanyok.Web | Razor components, authentication and UI |
| Nyomtatvanyok.Tests | Automated tests |

## Getting started

Requirements: .NET 10 SDK, SQL Server LocalDB on Windows, and optionally Visual Studio with ASP.NET and web development support.

From the solution directory, restore packages and configure the database before launching the application. The default connection string uses LocalDB; override it for another SQL Server instance.

```powershell
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.16
dotnet ef database update --project Nyomtatvanyok.Data --startup-project Nyomtatvanyok.Web
```

To create a local administrator, configure your own credentials using .NET user secrets (replace the placeholders):

```powershell
dotnet user-secrets set "AdminAccount:Email" "admin@example.com" --project Nyomtatvanyok.Web
dotnet user-secrets set "AdminAccount:Password" "YOUR_STRONG_LOCAL_PASSWORD" --project Nyomtatvanyok.Web
```

Run the application in Development mode (for example using the Visual Studio HTTPS launch profile):

```powershell
dotnet run --project Nyomtatvanyok.Web --launch-profile https
```

Open the URL printed in the terminal. Run tests with `dotnet test`.

## Notes

This is an educational project, not a production-ready document signing service. The configured email sender is a no-op implementation. Local database contents and credentials are not distributed. The setup instructions have not been independently execution-tested.
