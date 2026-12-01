# A teammate's Dockerfile. It builds fine. In production, nothing answers on port 8080.
# Find out why WITHOUT reading this file first: build it, run it, and use
#   docker ps -a        docker logs <name>        docker inspect <name>
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build
WORKDIR /src
COPY src/Gateway/Gateway.csproj src/Gateway/
RUN dotnet restore src/Gateway/Gateway.csproj
COPY src/ src/
RUN dotnet publish src/Gateway/Gateway.csproj -c Release -o /app --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=80
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "AiGateway.dll"]
