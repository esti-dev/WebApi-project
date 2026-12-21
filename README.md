# Store Web API

An ASP.NET Core Web API built with **.NET 10** for a simple store: users, products, categories and orders. It follows a **REST API** architecture, with resource-based routes under `api/[controller]` and HTTP verbs used by their meaning.

## Architecture

The solution is split into layers. Each layer is its own project and references only the layers below it:

```
WebApi (application)  →  Services  →  Repositories  →  Entities
   └─ also uses DTOs
```

| Layer | Folder | Responsibility |
|---|---|---|
| **Application** | `WebApi/` | Controllers, middleware, AutoMapper profile and DI setup. Static client-side files (HTML, JS) are in `WebApi/wwwroot`. |
| **Services** | `Services/` | Business logic, e.g. rejecting a duplicate email or scoring password strength. |
| **Repositories** | `Repositories/` | Database access through Entity Framework Core (`storeDBContext`). |
| **Entities** | `Entities/` | The classes that map to the database tables. |
| **DTOs** | `DTOs/` | Data Transfer Objects that the API receives and returns. |

### DTOs
The API never sends entities to the client. DTOs are used to:
- **prevent circular references**, e.g. an order that points to its user, who points back to their orders, and
- **hide properties the client doesn't need**, e.g. a user's password is never returned.

DTOs are C# `record` types, a good fit for data transfer because they are short and value-based. Mapping between entities and DTOs is done with **AutoMapper** (`WebApi/AutoMapping.cs`).

### Dependency Injection
The layers communicate through **Dependency Injection**. Every repository and service is registered by its interface in `WebApi/Program.cs`, and each class receives its dependencies through its constructor.

## Database

- **SQL Server**, accessed with **Entity Framework Core** as the ORM.
- Both **Database-First** and **Code-First** were used. The entities and the `DbContext` were generated from the existing database with EF Core Power Tools, and EF migrations (`Repositories/Migrations`) keep the schema in sync.

## Main features

- **async/await everywhere:** all database work is asynchronous, from the repository up to the controller. A thread is released while it waits for the database, so the server can handle more requests at once.
- **OpenAPI:** all endpoints are documented with OpenAPI. Swagger UI is at `/swagger`, and the OpenAPI document is at `/openapi/v1.json`.
- **Configuration per environment:** settings are in `appsettings.json`, with one file per environment (`appsettings.Development.json`, `appsettings.Home.json`, `appsettings.School.json`).
- **Logging with NLog:** configured in `WebApi/nlog.config`. Logs are written to files, and errors are also sent by email.
- **Error handling middleware:** `ErrorHandlingMiddleware` catches any unhandled exception, logs it, and returns `500 Internal Server Error`.
- **Request rating middleware:** `RatingMiddleware` records every request to the API (`/api/...`) in the **Rating** table: host, method, path, referer, user agent and date.
- **HTTPS:** HTTP requests are redirected to HTTPS with `UseHttpsRedirection`.

## Running the project

Run from the solution folder:

```bash
dotnet build WebApi.slnx
dotnet run --project WebApi --no-launch-profile -e ASPNETCORE_ENVIRONMENT=Home     # local database
dotnet run --project WebApi --no-launch-profile -e ASPNETCORE_ENVIRONMENT=School   # school database
```

Apply the database migrations:

```bash
dotnet ef database update --project Repositories --startup-project WebApi --environment Home
```

## Tests

All tests are in `WebApi.Tests` (xUnit + Moq), with a happy-path and an unhappy-path test for every case:

- **Unit tests** for controllers, services and repositories.
- **Integration tests** for repositories, on a separate SQL Server test database that is created for the test run and then deleted.

```bash
dotnet test WebApi.slnx                                     # all tests
dotnet test WebApi.Tests --filter "Category!=Integration"   # unit tests only, no SQL Server needed
```
