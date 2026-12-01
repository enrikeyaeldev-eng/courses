# Contrato del proyecto final: el gateway de IA sobre la plataforma

[English](CAPSTONE.md) · **Español**

Los tres cursos comparten un servicio. El Curso 1 lo construye (`course-1-ai-engineering/capstone`). Este curso lo despliega y lo opera, con un gateway más simple ya listo en `gateway/`, para que nunca dependas de haber terminado el Curso 1. El Curso 3 lo ataca y lo asegura. Este archivo es el contrato entre la plataforma (el chart, los pipelines, los checkers) y *cualquier* gateway que pongas encima.

## Qué espera la plataforma de un gateway

| Necesidad | `gateway/` de este curso | Gateway del Curso 1 | Cómo se adapta la plataforma |
|---|---|---|---|
| Imagen de contenedor | `gateway/Dockerfile` | el Curso 1 no tiene → `platform/course1/Dockerfile` | cambia el contexto de build, nada más |
| Puerto HTTP | 8080 | 8080 (`ASPNETCORE_URLS=http://+:8080` en el Dockerfile) | ninguno |
| Liveness | `GET /healthz` (alias `/health/live`) | `GET /health/live` | values `probes.*.path` |
| Readiness | `GET /readyz` (alias `/health/ready`); 503 durante el drain o si el modelo/la BD vectorial no responde | `GET /health/ready` (Healthy/Degraded = 200) | `probes.readiness.path` |
| Chat | `POST /v1/chat/completions` (formato OpenAI, `stream: true` → SSE) | `POST /v1/chat` (+ `/v1/chat/stream`) | `tests.chatPath`; los checkers prueban `/v1/chat/completions` y, si no existe, `/v1/chat` |
| Autenticación | `Authorization: Bearer <key>` en `/v1/*` cuando se define `Gateway__ApiKey` | `Authorization: Bearer <key>` o `X-Api-Key`, claves en `Gateway__Clients__N__ApiKey` | el chart lleva un Secret a la variable correcta (ver `values-course1.yaml`) |
| Modelo | `mock` por defecto (determinista, gratis), `ollama` opcional | requiere Ollama (u OpenAI/Bedrock) | el lab 5.3 da Ollama dentro del clúster |
| Telemetría | OTLP cuando se define `OTEL_EXPORTER_OTLP_ENDPOINT`; `OTEL_SERVICE_NAME` | las mismas variables | `otel.endpoint`, `otel.serviceName` |
| Métricas que emiten ambos | `gateway.tokens`, `gateway.cost` (USD) → en Prometheus `gateway_tokens_total`, `gateway_cost_USD_total` | los mismos nombres | el proyecto final revisa `gateway_tokens_total` |
| Apagado ordenado | readiness cambia con SIGTERM y hace drain por `Gateway__ShutdownTimeoutSeconds` | el apagado por defecto de ASP.NET Core | `preStopSleepSeconds`, `terminationGracePeriodSeconds` |

El gateway de este curso también tiene cosas que existen solo para enseñar: los headers `X-Mock-Latency-Ms`, `X-Mock-Stream-Delay-Ms` y `X-Mock-Fail`, y los ajustes `Chaos__StartupDelaySeconds`, `Chaos__FailReadiness` y `Chaos__AllocateMb`. No dependas de ellos fuera de los labs.

Los endpoints y la configuración completos están en [CAPSTONE.md](CAPSTONE.md#this-courses-gateway-endpoints) (las tablas técnicas no cambian entre idiomas).

## Cambia al gateway de tu Curso 1

Hazlo después de que el proyecto final (lab 12.1) pase con el gateway listo. Toma 1–2 horas.

1. **Ollama con los modelos del Curso 1.** Haz el lab 5.3 (Ollama dentro del clúster) y descarga los modelos que usa el Curso 1:

   ```bash
   kubectl -n ollama exec ollama-0 -- ollama pull qwen3:0.6b
   ```

   ```bash
   kubectl -n ollama exec ollama-0 -- ollama pull all-minilm
   ```

2. **Pon tu gateway en el repo del proyecto final.** En `workspace/12.1/`, reemplaza el contenido de `gateway/` con tu carpeta `capstone/` del Curso 1 (conserva el nombre `gateway/`) y agrega ahí un `.dockerignore` con `**/bin`, `**/obj` y `**/TestResults`. Copia el Dockerfile:

   ```bash
   cp "$COURSE_ROOT/platform/course1/Dockerfile" gateway/Dockerfile && cp "$COURSE_ROOT/platform/course1/values-course1.yaml" .
   ```

3. **Cambia tres jobs en `.gitlab-ci.yml`:**
   - `unit-tests`: `dotnet test` sobre `gateway/tests/AiGateway.Tests` (y la clave del caché sobre sus `.csproj` y `Directory.Packages.props`).
   - `deploy`: agrega `-f values-course1.yaml` y quita los `--set` que choquen con él.
   - `smoke`: llama a `$EDGE/v1/chat` en lugar de `/v1/chat/completions`.
4. Corre el pipeline y `course check 12.1`. Los checkers prueban también `/v1/chat`, y buscan `gateway_tokens_total`, que emiten ambos gateways.

**Diferencias que vas a encontrar, y por qué son buenas lecciones:**

- El gateway del Curso 1 guarda el uso, el caché y el índice vectorial **en memoria**. Con 2 réplicas, cada pod tiene su propia copia, así que un mismo cliente puede ver números de uso distintos. `IUsageStore` e `IDistributedCache` del Curso 1 son los puntos de extensión para Redis; ese es el siguiente paso natural después de este curso.
- Su readiness **no** llama al proveedor del modelo, así que un pod está Ready aunque Ollama todavía esté cargando. Espera primeras respuestas lentas, y deja el timeout del HTTPRoute en 120 s o más.
- Su imagen es más grande (usa el runtime chiseled `-extra`, porque la app necesita los datos de globalización de ICU).

## Curso 3

El Curso 3 ataca y endurece esta misma plataforma: el chart, los guardrails de `platform/guardrails/`, las compuertas del pipeline y la telemetría son sus objetivos y sus herramientas. Mantén estable el contrato de arriba: si cambias un endpoint o una variable, actualiza este archivo y el chart juntos.
