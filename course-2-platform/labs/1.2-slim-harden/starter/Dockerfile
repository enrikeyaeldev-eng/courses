# Lab 1.2 — start from your 1.1 image and make it production-grade.
# Requirements are in the lesson; run `course check 1.2` often.
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble
WORKDIR /src
COPY . .
RUN dotnet publish src/Gateway/Gateway.csproj -c Release -o /app
WORKDIR /app
EXPOSE 8080
ENTRYPOINT ["dotnet", "Gateway.dll"]
