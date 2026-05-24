# MARW Contentieux API

Legal case management system for the Algerian Ministry of Religious Affairs and Wakfs (MARW).

## Tech Stack

- .NET 9 / ASP.NET Core Web API
- PostgreSQL 16
- Entity Framework Core 9
- MediatR (CQRS)
- FluentValidation
- Hangfire (background jobs)
- JWT authentication with refresh tokens
- BCrypt (password hashing)
- QuestPDF (PDF reports)
- ClosedXML (Excel export)
- Serilog (logging)
- Docker / Docker Compose / Nginx

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (for PostgreSQL and production deployment)

## Quick Start (Development)

```bash
# Start PostgreSQL
docker-compose up db -d

# Set a JWT signing key (required — appsettings uses a placeholder)
# PowerShell:
$env:JWT_KEY="your-dev-jwt-key-at-least-32-characters-long"

# Or use user secrets (recommended):
cd src/Contentieux.API
dotnet user-secrets set "Jwt:Key" "your-dev-jwt-key-at-least-32-characters-long"
cd ../..

# Run the API
cd src/Contentieux.API
dotnet run
```

The API listens on `http://localhost:5165` (see `Properties/launchSettings.json`). Migrations and seed data run automatically in Development.

- **Swagger UI:** http://localhost:5165/swagger
- **Health check:** http://localhost:5165/health
- **Liveness probe:** http://localhost:5165/health/live
- **Hangfire dashboard:** http://localhost:5165/hangfire (admin role required)

All API routes are prefixed with `/api/v1/`.

### Default seeded admin account

Seeding runs only when the database has no users.

| Field    | Value |
|----------|-------|
| Username | `admin` |
| Password | `admnMARWpass` (Development default) |

Set `ADMIN_DEFAULT_PASSWORD` before the first seed to override the default password. In Production, this variable is **required** — the application will not start seeding without it.

## Project Structure

```
MARW-contentieux-api/
├── Contentieux.sln
├── Dockerfile
├── docker-compose.yml
├── nginx/
├── src/
│   ├── Contentieux.API/            HTTP layer, controllers, middleware
│   ├── Contentieux.Application/    CQRS handlers, validators, DTOs
│   ├── Contentieux.Domain/         Entities, enums, domain interfaces
│   └── Contentieux.Infrastructure/ EF Core, auth, Hangfire jobs, services
└── tests/
    └── Contentieux.IntegrationTests/
```

## Build

```bash
dotnet build Contentieux.sln
```

## Configuration

Key settings in `appsettings.json`. Override via environment variables in production using either the variable name or the double-underscore config key format (e.g. `Database__ApplyMigrationsOnStartup`).

| Setting | Environment variable | Description |
|---------|---------------------|-------------|
| `ConnectionStrings:DefaultConnection` | `CONNECTION_STRING` | PostgreSQL connection string |
| — | `DB_PASSWORD` | PostgreSQL password (used by Docker Compose) |
| `Jwt:Key` | `JWT_KEY` | JWT signing key (min 32 characters, **required**) |
| — | `ADMIN_DEFAULT_PASSWORD` | Initial admin password for database seeding |
| `Cors:AllowedOrigins` | `CORS_ORIGINS` | Allowed frontend origin(s) |
| `Database:ApplyMigrationsOnStartup` | `Database__ApplyMigrationsOnStartup` | Apply EF migrations on startup |
| `Database:SeedData` | `Database__SeedData` | Seed roles, permissions, and admin user |
| `FileStorage:BasePath` | — | Document upload directory |
| `FileStorage:MaxFileSizeMb` | — | Max upload size (default: 20 MB) |
| `Jwt:RefreshTokenExpiryDays` | — | Refresh token lifetime (default: 7 days) |
| `DatabaseBackup:BackupPath` | — | Database backup directory |

Development JWT settings are in `appsettings.Development.json` (placeholder only). Set `JWT_KEY` via user secrets or an environment variable before running locally.

## Security

- **Rate limiting:** login and refresh endpoints are limited to 5 requests/minute; general API traffic to 100 requests/minute.
- **Account lockout:** 5 failed login attempts within 15 minutes locks the account for 30 minutes.
- **Production headers:** HSTS and security headers are enabled outside Development.
- **Secrets:** never commit real JWT keys, database passwords, or admin passwords. Set them via environment variables on the server.

## Running Tests

```bash
dotnet test Contentieux.sln
```

Integration tests use an in-memory database and the `Testing` environment (no PostgreSQL required).

## Production (Docker Compose)

Before first production deploy, set these environment variables:

```bash
JWT_KEY=<your-production-key-min-32-chars>
DB_PASSWORD=<your-postgres-password>
ADMIN_DEFAULT_PASSWORD=<strong-admin-password>
CORS_ORIGINS=https://your-frontend-domain.com
```

On Linux/macOS, export them before starting:

```bash
export JWT_KEY="your-production-key-min-32-chars"
export DB_PASSWORD="your-postgres-password"
export ADMIN_DEFAULT_PASSWORD="your-strong-admin-password"
export CORS_ORIGINS="https://your-frontend-domain.com"

docker-compose up -d
```

On Windows PowerShell:

```powershell
$env:JWT_KEY="your-production-key-min-32-chars"
$env:DB_PASSWORD="your-postgres-password"
$env:ADMIN_DEFAULT_PASSWORD="your-strong-admin-password"
$env:CORS_ORIGINS="https://your-frontend-domain.com"

docker-compose up -d
```

Docker Compose automatically sets `Database__ApplyMigrationsOnStartup=true` for the API service. On first startup with an empty database, migrations run and the admin user is seeded using `ADMIN_DEFAULT_PASSWORD`.

### Services

| Service | Port | Description |
|---------|------|-------------|
| `api`   | 5000 | ASP.NET Core API (direct access) |
| `db`    | 5432 | PostgreSQL 16 |
| `nginx` | 80/443 | Reverse proxy to the API |

Persistent volumes: `pgdata`, `uploads`, `backups`.

Place TLS certificates in `nginx/ssl/` before using HTTPS on port 443. The bundled `nginx.conf` proxies HTTP traffic on port 80.

### Background jobs (Hangfire)

Recurring jobs run automatically in non-Testing environments:

| Job | Schedule |
|-----|----------|
| Deadline checks | Daily at 08:00 |
| Deadline expiry | Daily at 00:05 |
| Hearing reminders | Daily at 08:00 |
| Unpaid invoice alerts | Weekly (Monday 09:00) |
| Archive old cases | Monthly (1st, 01:00) |
| Database backup | Daily at 02:00 |
| Log cleanup | Monthly (1st, 05:00) |
| Notification cleanup | Monthly (1st, 05:00) |

## API Overview

| Controller | Domain |
|------------|--------|
| `AuthController` | Login, refresh token, logout |
| `CasesController` | Legal cases, parties, intermediaries |
| `HearingsController` | Court hearings |
| `JudgmentsController` | Judgments and notifications |
| `DeadlinesController` | Procedural deadlines |
| `DocumentsController` | Case document upload/download |
| `InvoicesController` | Invoice lifecycle |
| `ContractsController` | Contract management |
| `PartiesController` | Party registry |
| `IntermediariesController` | Intermediary registry |
| `CorrespondencesController` | Official correspondence |
| `LegalServingsController` | Legal service records |
| `TemplatesController` | Document templates |
| `ReportsController` | PDF/Excel reports |
| `SearchController` | Global search |
| `NotificationsController` | User notifications |
| `ReferenceDataController` | Lookup data |
| `AdminController` | Users, settings, audit log |

All endpoints except auth and health checks require a valid JWT Bearer token.
