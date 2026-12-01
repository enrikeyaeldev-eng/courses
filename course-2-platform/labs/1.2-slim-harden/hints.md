## Hint 1
Run `course check 1.2` after each change — it tells you which requirement is still missing. Start with the two-stage structure: `FROM ... AS build` for the SDK, then a second `FROM` for the runtime.

## Hint 2
Layer caching: Docker reuses a layer only if everything before it is unchanged. So: `COPY src/Gateway/Gateway.csproj src/Gateway/` → `RUN dotnet restore src/Gateway/Gateway.csproj` → `COPY src/ src/` → `RUN dotnet publish ... --no-restore`. Runtime stage: `FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled`, `COPY --from=build /app .`, `USER $APP_UID`.

## Hint 3
Compare with `gateway/Dockerfile` (the course's reference image) — but only after trying. `.dockerignore` needs `**/bin/` and `**/obj/`.
