# syntax=docker/dockerfile:1
# Lab 1.2 solution — multi-stage, restore cached separately, chiseled non-root runtime.

# ---- build stage: full SDK, never shipped ----
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build
WORKDIR /src
# Restore first, in its own layer, so editing code does not re-download packages.
COPY src/Gateway/Gateway.csproj src/Gateway/
RUN dotnet restore src/Gateway/Gateway.csproj
COPY src/ src/
RUN dotnet publish src/Gateway/Gateway.csproj -c Release -o /app --no-restore /p:UseAppHost=false

# ---- runtime stage: chiseled (distroless) ASP.NET runtime, non-root by default ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled AS runtime
WORKDIR /app
COPY --from=build /app .
ARG APP_VERSION=0.1.0
ARG GIT_COMMIT=dev
ENV APP_VERSION=$APP_VERSION GIT_COMMIT=$GIT_COMMIT
# The base image already listens on 8080 (ASPNETCORE_HTTP_PORTS=8080) and runs as UID 1654 ("app").
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Gateway.dll"]
