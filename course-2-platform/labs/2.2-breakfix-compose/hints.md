## Hint 1
Start with `docker compose -p lab22 ps` (look at the PORTS column) and `curl -s localhost:8080/readyz` (the JSON tells you which dependency is unhappy).

## Hint 2
Two different networking mistakes: one in `ports:` (host→container mapping) and one in `VectorStore__Url` (what "localhost" means inside a container).

## Hint 3
`"8080:8080"` and `http://qdrant:6333`. Add `depends_on` with `condition: service_healthy` plus a qdrant healthcheck (copy it from lab 2.1) so startup order is reliable. Publishing qdrant on 6333 is not needed.
