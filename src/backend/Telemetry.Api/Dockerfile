ARG VERSION

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

COPY LICENSE.md /LICENSE.md

ARG VERSION
ENV APP_VERSION=${VERSION}

# fix cannot load library libgssapi_krb5.so.2 (postgres)
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

USER $APP_UID
WORKDIR /app

EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG VERSION
ENV Version=${VERSION}
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["Directory.Build.props", "Directory.Build.props"]
COPY ["Directory.Build.targets", "Directory.Build.targets"]
COPY ["Directory.Packages.props", "Directory.Packages.props"]

COPY ["src/backend/Telemetry.Api/Telemetry.Api.csproj", "src/backend/Telemetry.Api/"]
COPY ["src/backend/Telemetry.Migrations.Oracle/Telemetry.Migrations.Oracle.csproj", "src/backend/Telemetry.Migrations.Oracle/"]
COPY ["src/backend/Telemetry.Migrations.Postgres/Telemetry.Migrations.Postgres.csproj", "src/backend/Telemetry.Migrations.Postgres/"]
COPY ["src/backend/Telemetry.Migrations.Sqlite/Telemetry.Migrations.Sqlite.csproj", "src/backend/Telemetry.Migrations.Sqlite/"]
COPY ["src/backend/Telemetry.Migrations.SqlServer/Telemetry.Migrations.SqlServer.csproj", "src/backend/Telemetry.Migrations.SqlServer/"]

RUN dotnet restore "./src/backend/Telemetry.Api/Telemetry.Api.csproj"
RUN dotnet restore "./src/backend/Telemetry.Migrations.Oracle/Telemetry.Migrations.Oracle.csproj"
RUN dotnet restore "./src/backend/Telemetry.Migrations.Postgres/Telemetry.Migrations.Postgres.csproj"
RUN dotnet restore "./src/backend/Telemetry.Migrations.Sqlite/Telemetry.Migrations.Sqlite.csproj"
RUN dotnet restore "./src/backend/Telemetry.Migrations.SqlServer/Telemetry.Migrations.SqlServer.csproj"

COPY . .
RUN dotnet build "./src/backend/Telemetry.Api/Telemetry.Api.csproj" --no-restore -c "$BUILD_CONFIGURATION" -o /app/build
RUN dotnet build "./src/backend/Telemetry.Migrations.Oracle/Telemetry.Migrations.Oracle.csproj" --no-restore -c "$BUILD_CONFIGURATION" -o /app/build
RUN dotnet build "./src/backend/Telemetry.Migrations.Postgres/Telemetry.Migrations.Postgres.csproj" --no-restore -c "$BUILD_CONFIGURATION" -o /app/build
RUN dotnet build "./src/backend/Telemetry.Migrations.Sqlite/Telemetry.Migrations.Sqlite.csproj" --no-restore -c "$BUILD_CONFIGURATION" -o /app/build
RUN dotnet build "./src/backend/Telemetry.Migrations.SqlServer/Telemetry.Migrations.SqlServer.csproj" --no-restore -c "$BUILD_CONFIGURATION" -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./src/backend/Telemetry.Api/Telemetry.Api.csproj" --no-restore -c "$BUILD_CONFIGURATION" -o /app/publish /p:UseAppHost=false
RUN dotnet publish "./src/backend/Telemetry.Migrations.Oracle/Telemetry.Migrations.Oracle.csproj" --no-restore -c "$BUILD_CONFIGURATION" -o /app/migrations/oracle
RUN dotnet publish "./src/backend/Telemetry.Migrations.Postgres/Telemetry.Migrations.Postgres.csproj" --no-restore -c "$BUILD_CONFIGURATION" -o /app/migrations/postgres
RUN dotnet publish "./src/backend/Telemetry.Migrations.Sqlite/Telemetry.Migrations.Sqlite.csproj" --no-restore -c "$BUILD_CONFIGURATION" -o /app/migrations/sqlite
RUN dotnet publish "./src/backend/Telemetry.Migrations.SqlServer/Telemetry.Migrations.SqlServer.csproj" --no-restore -c "$BUILD_CONFIGURATION" -o /app/migrations/sqlserver

FROM base AS final
WORKDIR /app

COPY --from=publish /app/publish .
COPY --from=publish /app/migrations/oracle/Telemetry.Migrations.Oracle.dll .
COPY --from=publish /app/migrations/postgres/Telemetry.Migrations.Postgres.dll .
COPY --from=publish /app/migrations/sqlite/Telemetry.Migrations.Sqlite.dll .
COPY --from=publish /app/migrations/sqlserver/Telemetry.Migrations.SqlServer.dll .

ENTRYPOINT ["dotnet", "Telemetry.Api.dll"]
