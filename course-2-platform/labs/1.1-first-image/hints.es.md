## Pista 1
Cada TODO es una instrucción del Dockerfile: `FROM`, `WORKDIR`, `COPY`, `RUN`, `WORKDIR`, `ENTRYPOINT`. El ejemplo resuelto de la lección tiene la misma forma para otra aplicación.

## Pista 2
El contexto de build es `gateway/`, así que `COPY . .` copia `src/` y `tests/`. Publica solo el proyecto web: `dotnet publish src/Gateway/Gateway.csproj -c Release -o /app`.

## Pista 3
Si el contenedor arranca y luego se detiene, ejecuta `docker logs course-lab11`. "The application 'X.dll' does not exist" significa que el ENTRYPOINT apunta al archivo equivocado: el ensamblado se llama `Gateway.dll`.
