# Volunteer Management API

A REST API that connects people who want to volunteer with people who need help.
Built as an individual academic project, with teacher guidance.

## Tech Stack
C#, .NET 8, ASP.NET Core Web API, Entity Framework Core, SQL Server (LocalDB), Swagger

## Project Structure
- `projectAPI` - controllers and app configuration
- `ServiceBuisnessLogic` - services and DTOs
- `Repositories` - data access, DbContext and migrations
- `Entities` - domain models and repository interfaces

## Main Endpoints
| Method | Route | Description |
|---|---|---|
| GET, POST | `/api/Volunteer` | List / add volunteers |
| GET, PUT | `/api/Volunteer/{id}` | Get / update a volunteer |
| PUT | `/api/Volunteer/{id}/specialities` | Update specialities |
| GET, POST | `/api/Task` | List (with sorting and filters) / add tasks |
| GET, PUT | `/api/Task/{id}` | Get / update a task |
| GET | `/api/Task/opened` | List open tasks |
| PUT | `/api/Task/{id}/status` | Update task status |
| GET, POST | `/api/Assignments` | List / add assignments |
| GET, PUT | `/api/Assignments/{id}?idV=&idT=` | Get / update an assignment |

## Getting Started
Requires the .NET 8 SDK, SQL Server LocalDB and the EF Core CLI (`dotnet-ef`).

```bash
dotnet ef database update --project Repositories --startup-project projectAPI
dotnet run --project projectAPI
```

In development mode, open `/swagger` to try the API.
