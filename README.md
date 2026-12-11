# Telemetry Server for pyRevit

A high-performance .NET 10 Web API service designed to collect and store telemetry data
from [pyRevit](https://github.com/pyrevitlabs/pyRevit). It supports multiple database providers and can be easily
deployed using Docker.

## Project Structure

The project follows a Clean Architecture approach:

- **src/backend/Telemetry.Api**: Main application source code.
    - **Application**: Business logic, DTOs, mappings, and service interfaces.
    - **Domain**: Core domain models and entities.
    - **Infrastructure**: Database persistence, Entity Framework Core contexts, and external service implementations.
    - **Web**: ASP.NET Core controllers, middleware, and API configuration.
- **src/backend/Telemetry.Migrations.***: Separate projects for Entity Framework Core migrations (PostgreSQL, SQL
  Server,
  SQLite, Oracle).
- **src/frontend**: React dashboard for telemetry statistics.
- **tests**: Comprehensive test suite using [TUnit](https://github.com/thomhurst/TUnit).
    - **Telemetry.Api.UnitTests**: Isolated tests for business logic and mappings.
    - **Telemetry.Api.IntegrationTests**: End-to-end tests for API endpoints and database interactions.
- **telemetry-db**: Local directory for database persistence (used by Docker).

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker](https://www.docker.com/get-started) and [Docker Compose](https://docs.docker.com/compose/install/)

## Compilation

To build the project locally, run the following command from the root directory:

```bash
dotnet build telemetry-server.slnx
```

To run the application, see [Docker Deployment](#docker-deployment) or
[Manual Deployment](#manual-deployment-without-docker).

## Docker Deployment

The project provides several Docker Compose configurations to support different database backends.

### General Usage

To start the API using the pre-built image, you can pull the latest version:

```bash
docker pull ghcr.io/pyrevitlabs/telemetry-server:latest
```

To run the API and dashboard locally with PostgreSQL, copy `.env.example` to `.env` if needed and set the
`POSTGRES_DB`, `POSTGRES_USER`, and `POSTGRES_PASSWORD` values. The PostgreSQL override uses `postgres:19-alpine`.

```bash
ASPNETCORE_ENVIRONMENT=Development \
  docker compose -f docker-compose.yml -f docker-compose.postgres.yml up -d --build
```

Open the dashboard at http://localhost:3000 and check the API at http://localhost:8080/api/v2/status.
Use the language switcher in the dashboard header to choose English or Russian. The dashboard saves your choice
in the browser. On the Events tab, use the event type filter to narrow the totals, trend, and Revit version breakdown.

To follow the API and aggregation logs, use
`docker compose -f docker-compose.yml -f docker-compose.postgres.yml logs -f telemetry-api`.

To use another database, replace the PostgreSQL override with the matching file below:

```bash
docker compose -f docker-compose.yml -f docker-compose.<db-type>.yml up -d
```

### Supported Database Variants

| Database              | Command                                                                           |
|:----------------------|:----------------------------------------------------------------------------------|
| **PostgreSQL**        | `docker compose -f docker-compose.yml -f docker-compose.postgres.yml up -d`       |
| **SQL Server**        | `docker compose -f docker-compose.yml -f docker-compose.mssql.yml up -d`          |
| **SQLite**            | `docker compose -f docker-compose.yml -f docker-compose.sqlite.yml up -d`         |
| **Oracle**            | `docker compose -f docker-compose.yml -f docker-compose.oracle.yml up -d`         |
| **MongoDB (EF Core)** | `docker compose -f docker-compose.yml -f docker-compose.mongodb.yml up -d`        |
| **MongoDB (native)**  | `docker compose -f docker-compose.yml -f docker-compose.mongodb_native.yml up -d` |

> ❗IMPORTANT
> - **MySQL**: Support is currently unavailable because the necessary Entity Framework Core libraries have not yet been
>   ported to .NET 10.

### Environment Variables

Each database variant requires specific environment variables (usually defined in a `.env` file or passed directly). Key
variables include:

- `DbProvider`: Specifies the database provider (e.g., `postgres`, `mssql`, `sqlite`, `oracle`, `mongodb`,
  `mongodb_native`).
- `ConnectionStrings__DefaultConnection`: The connection string for the selected database.
- `ASPNETCORE_HTTP_PORTS`: The port the API listens to on (default: `8080`).
- `VITE_API_BASE_URL`: The API URL reachable from the dashboard user's browser. Set it before building the
  dashboard if the API is served remotely. If the API and dashboard have different origins, add the dashboard
  origin to `Cors:AllowedOrigins` in the API configuration.

## Aggregated statistics

Daily command and Revit event aggregates are stored in the configured database. The worker runs in
UTC and is configured through the `Statistics` section:

```json
"Statistics": {
  "Enabled": true,
  "ScheduleUtc": "02:00",
  "ReprocessDays": 3,
  "BatchSize": 5000
}
```

On startup the worker retries jobs left in `running`, including dates outside the recent window, and fills missing
daily aggregates from the earliest telemetry record. It recalculates the last `ReprocessDays` completed UTC days
at startup and at the scheduled time. Run one statistics worker per database so that startup recovery only picks
up jobs left by a previous process.

Timestamp indexes support aggregation of scripts and events. Relational migrations create the indexes, and the
statistics worker ensures they exist on startup for both MongoDB providers.

The worker trims usernames and converts them to lowercase when building daily aggregates. The `username` filter
and user detail route use the same normalization. Previously stored aggregates pick up the change when reprocessed.

Endpoints under `/api/v2/statistics` include `overview`, paginated `commands`, `extensions`, and `users` rankings
and their detail routes, `commands/top`, `extensions/top`, `users/top`, `trend`, `commands/results`, `events`,
`events/trend`, `events/revit-versions`, `revit-versions`, and `filter-options`. Supported filters include the
inclusive UTC dates `fromUtc` and `toUtc` (`YYYY-MM-DD`), as well as `extensionId`, `commandId`, `username`, and
`revitVersion` where applicable. Use `eventType` to filter event statistics, including the event totals in `overview`
and the event breakdown by Revit version in `events/revit-versions`. In user details, `topCommands` entries
include `displayName` when a command name is available.

## API Endpoints

The API is versioned (currently `v2`).

- `POST /api/v2/scripts`: Submit pyRevit script execution telemetry.
- `POST /api/v2/events`: Submit pyRevit event telemetry.
- `GET /api/v2/status`: Check service and database connection status.
- `GET /metrics`: Prometheus metrics for monitoring.
- `GET /swagger`: OpenAPI/Swagger documentation (in Development mode).

## API Documentation

When running in **Development** mode, the application provides interactive API documentation
using [Swagger (OpenAPI)](https://swagger.io/).

To access the Swagger UI:

1. Start the application in Development mode (`ASPNETCORE_ENVIRONMENT=Development`).
2. Navigate to `http://localhost:8080/swagger` (or your configured port).

From the Swagger UI, you can explore all available endpoints, view request/response schemas, and test the API directly
from your browser.

## Monitoring

The application exposes Prometheus metrics at the `/metrics` endpoint. This can be used to monitor the service's health,
request rates, and performance using [Prometheus](https://prometheus.io/) and [Grafana](https://grafana.com/).

To view the metrics:

1. Start the application.
2. Navigate to `http://localhost:8080/metrics` (or your configured port).

## Testing

The project uses [TUnit](https://github.com/thomhurst/TUnit), a modern testing framework for .NET, taking advantage of
the latest features in .NET 10.

### Unit Tests

Unit tests focus on isolated business logic and data mappings. They do not require any external dependencies.

To run unit tests:

```bash
dotnet run --project tests/Telemetry.Api.UnitTests/Telemetry.Api.UnitTests.csproj
```

### Integration Tests

Integration tests verify the end-to-end functionality of the API, including database persistence. These tests
use [Testcontainers](https://testcontainers.com/) to spin up actual database instances (except for SQLite) during the
test execution. For every provider, they cover telemetry ingestion, daily aggregation through the statistics API,
and recovery of interrupted jobs after a restart.

**Prerequisites:** Docker must be running on your machine to execute integration tests for PostgreSQL, SQL Server,
Oracle, and MongoDB.

To run integration tests:

```bash
dotnet run --project tests/Telemetry.Api.IntegrationTests/Telemetry.Api.IntegrationTests.csproj -- \
  --maximum-parallel-tests 2
```

To run only SQLite, add `--treenode-filter '/*/*/SqliteIntegrationTests/*'` after `--`.
The other provider classes are `PostgresIntegrationTests`, `MsSqlIntegrationTests`, `OracleIntegrationTests`,
`MongoDbIntegrationTests`, and `MongoDBNativeIntegrationTests`.

## Manual Deployment (Without Docker)

To run the server manually, follow these steps to build, configure, and publish the application.

### Build and Publish

1. **Publish the project:**
   Publish the API and its relational migration assemblies to the same directory:

   ```bash
   dotnet publish src/backend/Telemetry.Api/Telemetry.Api.csproj -c Release -o ./publish
   for provider in Oracle Postgres Sqlite SqlServer; do
     dotnet publish "src/backend/Telemetry.Migrations.$provider" -c Release -o ./publish || break
   done
   ```

2. **Navigate to the publish directory:**

   ```bash
   cd ./publish
   ```

### Configuration (appsettings.json)

Before running the server, you must configure the database provider and connection string in `appsettings.json`.

1. **Open `appsettings.json`** and add the following configuration:

   ```json
   {
     "DbProvider": "postgres",
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=telemetry;Username=postgres;Password=password"
     },
     "MongoDbDatabaseName": "telemetry",
     "Logging": {
       "LogLevel": {
         "Default": "Information",
         "Microsoft.AspNetCore": "Warning"
       }
     },
     "AllowedHosts": "*"
   }
   ```

2. **Configuration Options:**
    - `DbProvider`: Set to one of `postgres`, `mssql`, `sqlite`, `oracle`, `mongodb`, or `mongodb_native`.
    - `ConnectionStrings:DefaultConnection`: Provide the appropriate connection string for your database.
    - `MongoDbDatabaseName`: Optional database name for `mongodb` and `mongodb_native`. It defaults to
      `pyrevit-telemetry`.

### Running the Server

Start the application using the `dotnet` CLI:

```bash
dotnet Telemetry.Api.dll
```

The server will start and listen on the default ports (usually `http://localhost:5000` or as configured via environment
variables).

## Database Migrations

The project uses Entity Framework Core (EF Core) to manage relational database schemas (PostgreSQL, SQL Server, SQLite,
Oracle).

### Prerequisites

You need the `dotnet-ef` tool for EF Core 10 installed globally:

```bash
dotnet tool install --global dotnet-ef --version '10.*'
```

### Creating a New Migration

If you modify the data models in the `Domain` or `Infrastructure` layers, you need to generate a new migration for each
supported database provider. Each database has its own project for migrations.

To generate migrations correctly, set the required environment variables for the target database and run the
`dotnet ef migrations add` command from the root directory.

#### Oracle

```bash
DbProvider=oracle ConnectionStrings__DefaultConnection="Data Source=localhost:1521/xe;User Id=test;Password=test" \
dotnet ef migrations add <MigrationName> \
    --project src/backend/Telemetry.Migrations.Oracle \
    --startup-project src/backend/Telemetry.Api \
    --context ApplicationDbContext
```

#### PostgreSQL

```bash
DbProvider=postgres ConnectionStrings__DefaultConnection="Host=localhost;Database=test;Username=test;Password=test" \
dotnet ef migrations add <MigrationName> \
    --project src/backend/Telemetry.Migrations.Postgres \
    --startup-project src/backend/Telemetry.Api \
    --context ApplicationDbContext
```

#### SQLite

```bash
DbProvider=sqlite ConnectionStrings__DefaultConnection="Data Source=telemetry.db" \
dotnet ef migrations add <MigrationName> \
    --project src/backend/Telemetry.Migrations.Sqlite \
    --startup-project src/backend/Telemetry.Api \
    --context ApplicationDbContext
```

#### SQL Server

```bash
DbProvider=mssql ConnectionStrings__DefaultConnection="Server=localhost;Database=test;User Id=sa;Password=test" \
dotnet ef migrations add <MigrationName> \
    --project src/backend/Telemetry.Migrations.SqlServer \
    --startup-project src/backend/Telemetry.Api \
    --context ApplicationDbContext
```

### Reviewing the generated files

New migration files will be created in their respective projects under the `Migrations` directory (e.g.,
`src/backend/Telemetry.Migrations.Postgres/Migrations`).

### Applying Migrations

- **Automatic:** The server automatically applies pending migrations on startup for all relational database providers.
- **Manual:** You can manually update the database using the following command (example for SQLite):

  ```bash
  DbProvider=sqlite ConnectionStrings__DefaultConnection="Data Source=telemetry.db" \
  dotnet ef database update \
      --project src/backend/Telemetry.Migrations.Sqlite \
      --startup-project src/backend/Telemetry.Api \
      --context ApplicationDbContext
  ```

> ❗NOTE  
> **MongoDB** does not use EF Core migrations. Changes to the MongoDB data structure are handled by the application at
> runtime (schema-less or through driver-level configuration).

## License

This project is licensed under the terms of the license included in the root directory.
