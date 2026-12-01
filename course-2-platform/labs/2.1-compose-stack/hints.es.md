## Pista 1
Cada TODO son pocas líneas de YAML bajo `services:`. Compose crea una red por proyecto; cada servicio se alcanza por su *nombre de servicio* (por eso el gateway usa `http://qdrant:6333`, nunca `localhost`).

## Pista 2
Un volumen con nombre va en dos lugares: dentro del servicio `volumes: ["qdrant-data:/qdrant/storage"]` y al final un `volumes:` de nivel superior con `qdrant-data:`. `depends_on` con condición es un mapa: `depends_on: { qdrant: { condition: service_healthy } }`.

## Pista 3
`docker compose -p lab21 -f workspace/2.1/compose.yaml ps` muestra la salud. Si qdrant se queda en "starting", ejecuta su healthcheck a mano: `docker compose -p lab21 exec qdrant bash -c '...'`.
