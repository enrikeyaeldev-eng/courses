---
title: "2 · Compose"
module: M2
minutes: 180
---

# 2 · Docker Compose: todo el stack de IA en tu laptop

[English](../en/02-compose.md) · **Español**

## Calentamiento

1. En un Dockerfile multi-stage, ¿los archivos de qué etapa terminan en la imagen final?
2. ¿Qué muestra `docker logs` que `docker ps -a` no muestra?
3. ¿Por qué nunca debes desplegar `:latest`?

<details><summary>Respuestas</summary>

1. Solo los que la etapa final copia (`COPY --from=build …`) más su imagen base.
2. El stdout/stderr del proceso, es decir, el mensaje de error real. `ps -a` solo muestra el estado y el código de salida.
3. Es un tag que se mueve, así que no puedes saber (ni reproducir) qué código corre.

</details>

## Por qué importa

Un gateway de IA nunca corre solo. Necesita una base de datos vectorial para la recuperación (RAG), y quieres trazas y métricas desde el primer día. **Docker Compose** describe varios contenedores, su red, su almacenamiento y su orden de arranque en un solo archivo YAML. Es la forma más rápida de levantar el stack completo en local, y las mismas ideas (nombres de servicio, salud, volúmenes) pasan directo a Kubernetes.

## Conceptos

- **Servicio**: la definición de un contenedor (imagen, env, puertos, volúmenes). Compose pone todos los servicios en una **red del proyecto** donde *el nombre del servicio es su nombre DNS*: el gateway llega a Qdrant en `http://qdrant:6333`, nunca en `localhost` (dentro de un contenedor, `localhost` es ese mismo contenedor).
- **`ports: "8080:8080"`**: `HOST:CONTENEDOR`. Solo sirve para que *tú* llegues a un servicio desde tu máquina. Entre servicios se usa el puerto del contenedor, sin mapeo.
- **Volumen con nombre**: almacenamiento administrado por Docker que sobrevive a `docker compose down` (pero no a `down -v`). Úsalo para bases de datos.
- **Healthcheck + `depends_on: condition: service_healthy`**: arranca el gateway solo cuando Qdrant responde de verdad, no cuando su contenedor apenas inició.
- **otel-lgtm**: un solo contenedor con un colector de OpenTelemetry, Prometheus (métricas), Tempo (trazas), Loki (logs) y Grafana. Ideal para aprender, no para producción.

```mermaid
flowchart LR
  tu((tú)) -- localhost:8080 --> gw[gateway]
  gw -- http://qdrant:6333 --> q[(qdrant\nvolumen con nombre)]
  gw -- OTLP lgtm:4317 --> l[lgtm\nGrafana :3000]
  tu -- localhost:3000 --> l
```

<a id="lab-21"></a>

## Lab 2.1: el stack local de IA (2 h) ★ compuerta

`course start 2.1` y completa `workspace/2.1/compose.yaml`: Qdrant con volumen con nombre y healthcheck, el stack LGTM, y el gateway conectado a ambos, que arranque solo cuando Qdrant esté sano.

- **Predice:** ejecutas `docker compose down` y luego `up` otra vez. ¿Sigue ahí el documento RAG que guardaste? ¿Y después de `down -v`?
- El checker guarda un documento, reinicia el stack, lo vuelve a consultar y busca la **traza** de tu petición en Tempo.
- Después abre Grafana en http://localhost:3000 → Explore → Tempo y recorre una traza. Lo harás "en serio" en el módulo 10.

<a id="lab-22"></a>

## Lab 2.2: break-fix (1 h) ★

El `compose.yaml` de un compañero "funciona en su máquina". Aquí no: el gateway no responde y, cuando lo arreglas, falla el RAG. Encuentra las dos fallas con `docker compose ps`, `docker compose logs gateway` y `curl`. Luego explica cada una en una oración en `diagnosis.md`.

## Preguntas de repaso

1. Dentro del contenedor del gateway, ¿por qué falla `http://localhost:6333`, y cuál es la URL correcta?
2. En `ports: "8081:8080"`, ¿qué número está en tu máquina?
3. ¿Qué diferencia hay entre `depends_on: [qdrant]` y `depends_on: { qdrant: { condition: service_healthy } }`?
4. ¿Qué comando borra los volúmenes con nombre, y cuándo lo usarías a propósito?
5. ¿Qué tres señales recoge el stack LGTM, y qué componente guarda cada una?

<details><summary>Respuestas</summary>

1. `localhost` es el propio contenedor del gateway. Usa el nombre del servicio: `http://qdrant:6333`.
2. 8081 (host:contenedor).
3. El primero solo espera a que el contenedor *inicie*. El segundo espera a que su healthcheck pase.
4. `docker compose down -v`, cuando quieres empezar realmente de cero (por ejemplo, una base de datos local corrupta).
5. Métricas → Prometheus, trazas → Tempo, logs → Loki, todo visible en Grafana.

</details>

**Lectura breve (en inglés):** [Compose: depends_on](https://docs.docker.com/reference/compose-file/services/#depends_on) · [Networking in Compose](https://docs.docker.com/compose/how-tos/networking/)
