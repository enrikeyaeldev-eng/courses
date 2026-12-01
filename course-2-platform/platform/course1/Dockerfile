# Container image for the Course 1 gateway (course-1-ai-engineering/capstone), Course 2 style.
# Build from the Course 1 capstone folder:
#   docker build -f course-2-platform/platform/course1/Dockerfile -t localhost:5001/ai-gateway-c1:1.0.0 course-1-ai-engineering/capstone
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build
WORKDIR /src
# 1. Restore in its own layer: only re-runs when the project or package versions change.
COPY Directory.Build.props Directory.Packages.props ./
COPY src/AiGateway/AiGateway.csproj src/AiGateway/
RUN dotnet restore src/AiGateway/AiGateway.csproj
# 2. Build and publish.
COPY src/ src/
RUN dotnet publish src/AiGateway/AiGateway.csproj -c Release -o /app --no-restore

# "-extra" chiseled variant: includes ICU and time zone data (the Course 1 gateway does not run in invariant mode).
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra
WORKDIR /app
COPY --from=build /app .
COPY data/ ./data/
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "AiGateway.dll"]
