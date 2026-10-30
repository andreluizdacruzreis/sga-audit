# Optional Azure runtime with pg_dump. Build from repository root.
FROM node:22-bookworm-slim AS ui
WORKDIR /ui
COPY frontend/package*.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build -- --dest /ui/output

FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build
WORKDIR /source
COPY backend/ ./backend/
COPY release.json ./release.json
RUN dotnet publish backend/src/SGA.Api/SGA.Api.csproj -c Release -o /publish -m:1

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS runtime
ARG PG_CLIENT_MAJOR=18
USER root
RUN apt-get update && apt-get install -y --no-install-recommends curl ca-certificates \
    && mkdir -p /usr/share/postgresql-common/pgdg \
    && curl --fail --show-error --silent https://www.postgresql.org/media/keys/ACCC4CF8.asc -o /usr/share/postgresql-common/pgdg/apt.postgresql.org.asc \
    && echo 'deb [signed-by=/usr/share/postgresql-common/pgdg/apt.postgresql.org.asc] https://apt.postgresql.org/pub/repos/apt noble-pgdg main' > /etc/apt/sources.list.d/pgdg.list \
    && apt-get update && apt-get install -y --no-install-recommends postgresql-client-${PG_CLIENT_MAJOR} \
    && ln -s /usr/lib/postgresql/${PG_CLIENT_MAJOR}/bin/pg_dump /usr/local/bin/sga-pg-dump \
    && rm -rf /var/lib/apt/lists/* \
    && install -d -m 700 -o app -g app /tmp/sga-private-dumps
WORKDIR /app
COPY --from=build /publish/ ./
COPY --from=ui /ui/output/ ./wwwroot/
# All secrets and connection settings must be injected by the hosting environment.
ENV ASPNETCORE_HTTP_PORTS=8080 \
    DatabaseBackups__PgDumpPath=/usr/local/bin/sga-pg-dump \
    DatabaseBackups__StoragePath=/tmp/sga-private-dumps \
    DatabaseBackups__SslRootCertificate=/etc/ssl/certs/ca-certificates.crt
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet","SGA.Api.dll"]
