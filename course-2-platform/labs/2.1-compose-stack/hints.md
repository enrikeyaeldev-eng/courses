## Hint 1
Each TODO is a few lines of YAML under `services:`. Compose creates one network per project; every service is reachable by its *service name* (that's why the gateway uses `http://qdrant:6333`, never `localhost`).

## Hint 2
Named volume = two places: under the service `volumes: ["qdrant-data:/qdrant/storage"]` and at the bottom a top-level `volumes:` with `qdrant-data:`. `depends_on` with a condition is a map: `depends_on: { qdrant: { condition: service_healthy } }`.

## Hint 3
`docker compose -p lab21 -f workspace/2.1/compose.yaml ps` shows health. If qdrant stays "starting", run its healthcheck by hand: `docker compose -p lab21 exec qdrant bash -c '...'`.
