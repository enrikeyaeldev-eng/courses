## Pista 1
Empieza con `docker compose -p lab22 ps` (mira la columna PORTS) y `curl -s localhost:8080/readyz` (el JSON te dice qué dependencia falla).

## Pista 2
Son dos errores de red distintos: uno en `ports:` (mapeo host→contenedor) y otro en `VectorStore__Url` (qué significa "localhost" dentro de un contenedor).

## Pista 3
`"8080:8080"` y `http://qdrant:6333`. Agrega `depends_on` con `condition: service_healthy` y un healthcheck para qdrant (cópialo del lab 2.1) para que el orden de arranque sea confiable. Publicar qdrant en 6333 no hace falta.
