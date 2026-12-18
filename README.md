# TodoTracker

A to-do list Web API built with ASP.NET Core 8 using Clean Architecture
(Domain, Application, Infrastructure and `Todo Api` projects), MediatR,
FluentValidation, EF Core (SQL Server) and JWT authentication.

## Requirements

- .NET 8 SDK
- SQL Server (LocalDB, Express or full)

## Configuration

`Todo Api/appsettings.json` holds non-secret settings. Secrets must be provided
outside source control.

| Setting | How to set |
|---|---|
| `Jwt:Key` (**required**, at least 32 characters) | `dotnet user-secrets set "Jwt:Key" "<random value>" --project "Todo Api"`, or the environment variable `Jwt__Key` |
| `ConnectionStrings:DefaultConnection` | user-secrets or `ConnectionStrings__DefaultConnection` |
| `Jwt:ExpireMinutes` | token lifetime in minutes (default 10080 = 7 days) |

The API refuses to start if `Jwt:Key` is missing or too short. A random key can
be generated with PowerShell:

```powershell
[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
```

## Running

```bash
dotnet tool restore            # if you use the dotnet-ef local tool
dotnet ef database update --project TodoListApp.Infrastructure --startup-project "Todo Api"
dotnet run --project "Todo Api"
```

Swagger UI is available at `/swagger` in the Development environment.

## API overview

All endpoints except `Register` and `Authenticate` require a `Bearer` token.

| Method | Route | Description |
|---|---|---|
| POST | `/api/Users/Register` | Create an account |
| POST | `/api/Users/Authenticate` | Log in, returns a JWT |
| PUT | `/api/Users/Settings` | Change email and/or password of the current user |
| GET | `/api/Todos/List` | Current user's todos |
| POST | `/api/Todos/Create` | Create a todo |
| PUT | `/api/Todos/{id}` | Partially update a todo |
| GET | `/api/Categories/GetAll` | Current user's categories |
| POST | `/api/Categories/Create` | Create a category |
| GET | `/api/Categories/{id}` | Get one of the current user's categories |
| PUT | `/api/Categories/name/{id}` | Rename a category |
| DELETE | `/api/Categories/{id}` | Delete a category |

Errors are returned as RFC 7807 `application/problem+json`: 400 (domain rule),
403 (not the owner), 404 (not found or not yours), 409 (duplicate email or
username), 422 (validation) and 500 (unexpected; details are hidden outside
Development).
