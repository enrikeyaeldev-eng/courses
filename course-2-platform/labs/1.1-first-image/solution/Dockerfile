# Lab 1.1 — simplest working image: one stage, built with the SDK.
# It works, but it is big and runs as root. Lab 1.2 fixes both.
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble
WORKDIR /src
COPY . .
RUN dotnet publish src/Gateway/Gateway.csproj -c Release -o /app
WORKDIR /app
EXPOSE 8080
ENTRYPOINT ["dotnet", "Gateway.dll"]
