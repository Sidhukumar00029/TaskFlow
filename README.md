# TaskFlow

A full-stack project & task management app built on .NET 8 — demonstrates a clean multi-project architecture, JWT authentication, EF Core, and a Blazor WebAssembly SPA with a drag-and-drop Kanban board.

## Architecture

| Project | Purpose |
|---|---|
| `TaskFlow.Api` | ASP.NET Core Web API — Identity + JWT auth, EF Core (SQLite), REST endpoints, Swagger |
| `TaskFlow.Web` | Blazor WebAssembly SPA — dashboard, project management, Kanban board |
| `TaskFlow.Domain` | EF Core entities (`ApplicationUser`, `ProjectEntity`, `TaskItem`) |
| `TaskFlow.Shared` | DTOs shared between API and client |

**Stack:** ASP.NET Core 8, Entity Framework Core (SQLite), ASP.NET Core Identity, JWT Bearer auth, Blazor WebAssembly, hand-rolled CSS (no UI framework dependency).

## Features

- Register / login with JWT-based auth, persisted client-side, auto-attached to API calls
- Projects: create, list, delete, per-project progress tracking
- Tasks: create, delete, drag-and-drop between To Do / In Progress / Done columns
- Dashboard: aggregate stats (total tasks, in progress, done, overdue) with a completion bar
- Seeded demo data on first run

## Running locally

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

**1. API** (from the solution root):

```
dotnet run --project TaskFlow.Api --launch-profile https
```

First run applies EF Core migrations automatically and seeds demo data into `TaskFlow.Api/taskflow.db`. Swagger UI is available at the printed HTTPS URL + `/swagger`.

**2. Web client** (separate terminal):

```
dotnet run --project TaskFlow.Web --launch-profile https
```

Open the printed URL (defaults to `https://localhost:7242`). On first run Windows may prompt to trust the local dev HTTPS certificate — accept it, or run `dotnet dev-certs https --trust` once beforehand.

If `TaskFlow.Web/wwwroot/appsettings.json`'s `ApiBaseUrl` doesn't match the API's actual port, update it to match.

**Demo login:** `demo@taskflow.dev` / `Demo123!`

## Notes

- Database is SQLite (`taskflow.db`), created automatically — no external DB setup needed.
- JWT signing key lives in `TaskFlow.Api/appsettings.json` for demo purposes; move to user-secrets/environment variables before any real deployment.
