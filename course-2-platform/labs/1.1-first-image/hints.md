## Hint 1
Each TODO is one Dockerfile instruction: `FROM`, `WORKDIR`, `COPY`, `RUN`, `WORKDIR`, `ENTRYPOINT`. The worked example in the lesson has the same shape for a different app.

## Hint 2
The build context is `gateway/`, so `COPY . .` copies `src/` and `tests/`. Publish only the web project: `dotnet publish src/Gateway/Gateway.csproj -c Release -o /app`.

## Hint 3
If the container starts and then stops, run `docker logs course-lab11`. "The application 'X.dll' does not exist" means the ENTRYPOINT names the wrong file — the assembly is `Gateway.dll`.
