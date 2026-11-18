# EventManagement

An event management platform built as a portfolio project: an ASP.NET Core Web API with a Blazor WebAssembly client.

## Tech stack

- .NET 10, ASP.NET Core Web API
- Blazor WebAssembly (standalone)
- Entity Framework Core with SQL Server (LocalDB for development)
- ASP.NET Core Identity (password hashing only) and JWT Bearer authentication
- Bootstrap 5

## Solution structure

```
EventManagement.Shared    DTOs, enums, paging model (no EF Core)
EventManagement.Data      EF Core context, entities, repositories, unit of work, migrations
EventManagement.Services  Business logic, mapping, JWT token service
EventManagement.Api       Web API (startup project)
EventManagement.Client    Blazor WebAssembly client (references Shared only)
```

## Getting started

### Prerequisites

- .NET 10 SDK
- SQL Server LocalDB (included with Visual Studio)
- EF Core tools: `dotnet tool install --global dotnet-ef`

### 1. Configure secrets (API project)

From the `EventManagement.Api` folder:

```
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your connection string>"
dotnet user-secrets set "Jwt:Key" "<at least 32 characters, random>"
dotnet user-secrets set "AdminSeed:Email" "<admin email>"
dotnet user-secrets set "AdminSeed:Password" "<admin password>"
```

Secrets are never stored in the repository. The admin account is created from these values on startup.

### 2. Apply migrations

From the solution folder:

```
dotnet ef database update --project EventManagement.Data --startup-project EventManagement.Api
```

### 3. Run

Start the API and the Client (for example from Visual Studio with multiple startup projects, or with `dotnet run` in each project folder). The Client reads the API address from `wwwroot/appsettings.json` (`ApiBaseUrl`).

## Roles

- **Participant:** default role for new accounts. Can register for published events.
- **Organizer:** can create, edit (drafts only), publish and cancel their own events. Requested by participants and approved by an admin.
- **Admin:** can approve organizer requests, see and cancel any event.

## CORS

Allowed origins come from the `Cors:AllowedOrigins` setting. The localhost origins are only in `appsettings.Development.json`. In production, set the client address with an environment variable, for example `Cors__AllowedOrigins__0`. An empty list allows no origin.

## Architecture decisions

- **Layered design:** controllers only talk to services; services use the unit of work and repositories. Entities never leave the service layer; mapping to DTOs is done with extension methods.
- **Result enums:** services return result enums (for example `NotFound`, `Forbidden`, `InvalidState`) and controllers map them to HTTP status codes.
- **Single save per operation:** each service method calls `SaveChangesAsync` once, so related changes (for example a new venue and an event) are saved together.
- **Seed data:** categories, venues and sample events are seeded with `HasData`. The admin account is seeded from configuration at startup so that no credentials end up in migrations.

## Known limitations

- Seat reservation is not atomic under concurrent registrations.
- Role changes need a new login.
- Changing a password does not revoke existing tokens yet.
- The token is stored in `localStorage`.
- No email confirmation and no notifications.

