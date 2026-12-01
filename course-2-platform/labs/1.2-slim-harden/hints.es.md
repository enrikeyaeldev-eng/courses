## Pista 1
Ejecuta `course check 1.2` después de cada cambio: te dice qué requisito falta. Empieza por la estructura de dos etapas: `FROM ... AS build` con el SDK y luego un segundo `FROM` para el runtime.

## Pista 2
Caché de capas: Docker reutiliza una capa solo si todo lo anterior no cambió. Entonces: `COPY src/Gateway/Gateway.csproj src/Gateway/` → `RUN dotnet restore src/Gateway/Gateway.csproj` → `COPY src/ src/` → `RUN dotnet publish ... --no-restore`. Etapa de runtime: `FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled`, `COPY --from=build /app .`, `USER $APP_UID`.

## Pista 3
Compara con `gateway/Dockerfile` (la imagen de referencia del curso), pero solo después de intentarlo. `.dockerignore` necesita `**/bin/` y `**/obj/`.
