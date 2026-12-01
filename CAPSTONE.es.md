# CAPSTONE — AI Gateway

[English](CAPSTONE.md) · **Español**

El AI gateway es un servicio ASP.NET Core en .NET 10 que se sienta entre las aplicaciones y los proveedores de modelos. El Curso 1 lo construye; el Curso 2 lo despliega y lo opera; el Curso 3 lo ataca y lo asegura. Este archivo es el contrato entre los tres cursos: si cambias una interfaz aquí, actualiza este archivo.

## Arquitectura

```mermaid
flowchart LR
  App[Client apps<br/>API key] -->|HTTP /v1/*| GW
  Agent[MCP clients<br/>agents, IDEs] -->|POST /mcp| GW
  subgraph GW[AI Gateway]
    Auth[API-key auth] --> RL[Rate limiter<br/>per client]
    RL --> EP[Endpoints]
    EP --> Guard[Injection screen<br/>budget guard]
    Guard --> Pipe
    subgraph Pipe[Chat pipeline - IChatClient middleware]
      OT[OpenTelemetry] --> Cache[Cache<br/>per client] --> Usage[Usage and cost] --> PII[PII redaction] --> FB[Fallback]
    end
    EP --> RAG[RAG service<br/>chunker + vector index]
    EP --> Tools[Tool registry<br/>allowlist + trifecta check]
  end
  FB --> Ollama[(Ollama<br/>local, free)]
  FB --> OpenAI[(OpenAI-compatible<br/>e.g. Gemini)]
  FB --> Bedrock[(AWS Bedrock<br/>paid)]
  OT -.OTLP.-> Obs[(Trace/metric backend)]
```

## Estructura del repositorio

```
capstone/
  AiGateway.slnx
  Directory.Build.props        net10.0, nullable, central package management
  Directory.Packages.props     every package version (single place to bump)
  src/AiGateway/               the service (one ASP.NET Core project, feature folders)
    Program.cs                 composition root: DI, middleware, endpoints
    Configuration/             GatewayOptions (all settings), API-key auth
    Providers/                 ChatClientFactory, ModelRouter, GatewayChatClients (pipeline)
    Chat/                      DTOs, mapping, SSE writer, endpoint definitions
    Prompts/                   prompt templates (*.md) + renderer
    Structured/                structured extraction + TicketTriage
    Tools/                     tools, registry, tool loop
    Mcp/                       MCP server tools + MCP client tool source
    Routing/                   fallback, rate-limit policy, cache policy
    Observability/             usage store, usage tracking, telemetry, secret redaction, budget guard
    Rag/                       chunker, vector index, RAG service, handbook indexer
    Security/                  PII redaction, injection screen, untrusted-content wrapping, trifecta check
    Agents/                    Agent Framework workflow (extension E1)
    Health/                    readiness check
  evals/AiGateway.Evals/       eval harness + live runner + datasets/*.jsonl
  tests/AiGateway.Tests/       xUnit: Lab01..Lab11, LabE1 (offline, fakes), Live (Category=Live)
  data/handbook/               RAG corpus (fictional sample docs)
  requests.http                ready-made HTTP requests
```

## Interfaz HTTP

Todas las rutas `/v1/*` y `/mcp` necesitan `Authorization: Bearer <key>` (o `X-Api-Key: <key>`). Los errores son JSON `{"error": "..."}` o problem details RFC 9457.

| Método y ruta | Cuerpo | Respuesta | Notas |
|---|---|---|---|
| `GET /health/live` | — | `Healthy` | Liveness: el proceso está vivo. Sin autenticación. |
| `GET /health/ready` | — | `Healthy` / `Degraded` / `Unhealthy` | Readiness: la configuración es usable. **No** llama a los proveedores. Sin autenticación. |
| `POST /v1/chat` | `{ model?, messages:[{role,content}], temperature?, maxTokens?, useTools? }` | `{ model, content, finishReason, usage:{inputTokens,outputTokens,totalTokens,costUsd} }` | `model` es un alias (por defecto `default`) |
| `POST /v1/chat/stream` | igual que `/v1/chat` | `text/event-stream`: `data: {"delta":"…"}` … `event: done` | Server-Sent Events |
| `POST /v1/triage` | `{ text }` | `{ category, priority, summary, language, requiresHuman }` | Salida estructurada |
| `POST /v1/rag/ask` | `{ question }` | `{ answer, citations:[{number,sourceId,heading}], invalidCitations, sourcesUsed }` | RAG sobre `data/handbook` |
| `POST /v1/agents/briefing` | `{ topic }` | `{ plan, draft, approved, rounds, feedback }` | Extensión E1 |
| `GET /v1/usage` | — | `[{ clientId, model, requests, inputTokens, outputTokens, costUsd }]` | Solo el uso del cliente que llama |
| `GET /v1/models` | — | `[{ alias, providers, models }]` | Sin endpoints ni keys |
| `POST /mcp` | MCP JSON-RPC (Streamable HTTP, sin estado) | MCP | Herramientas: `list_models`, `get_my_usage` |

Códigos de estado: `400` petición inválida / bloqueada por el filtro de inyección · `401` key faltante o inválida · `402` presupuesto mensual agotado · `429` límite de peticiones (+ `Retry-After`) · `501` un TODO de lab aún sin implementar · `502` falló la salida estructurada · `503` fallaron todos los proveedores.

## Configuración (variables de entorno)

Todo se lee de la sección `Gateway`. En variables de entorno usa `__` para anidar. La tabla completa de variables, con sus valores por defecto, está en la [versión en inglés](CAPSTONE.md#configuration-environment-variables). Las más importantes:

- `Gateway__Providers__<nombre>__Type` / `__Endpoint` / `__Model` / `__ApiKey` (secreto) / `__Region`: proveedores.
- `Gateway__Routes__<alias>__<i>`: lista ordenada de proveedores por alias.
- `Gateway__Clients__<i>__Id` / `__ApiKey` (secreto) / `__RequestsPerMinute` / `__AllowedTools__<j>` / `__MonthlyBudgetUsd`: clientes de la API.
- `Gateway__Telemetry__LogContent` (`false`; mantenlo apagado), `OTEL_EXPORTER_OTLP_ENDPOINT`, `OTEL_SERVICE_NAME`: telemetría.
- `ASPNETCORE_URLS`: dirección de escucha (en contenedores, `http://+:8080`).

El gateway **se niega a arrancar** si la lista de herramientas permitidas de un cliente forma el lethal trifecta (ver Módulo 10).

## Puertos y dependencias

- Escucha en el **5080** en local (perfil de arranque) o en lo que diga `ASPNETCORE_URLS`. La imagen de contenedor del Curso 2 usa el **8080**.
- Necesita al menos un proveedor alcanzable para el chat. Con la configuración por defecto: Ollama en el **11434** con `qwen3:1.7b` y `all-minilm` descargados.
- El estado está **en memoria** (registro de uso, caché, índice vectorial): sirve para una sola instancia. El Curso 2 lo cambia por Redis y una base de datos para varias réplicas: `IUsageStore` e `IDistributedCache` son los puntos de cambio.

## Pruebas

- `dotnet test capstone/AiGateway.slnx --filter "Category!=Live"`: la suite sin conexión. Debe estar en verde en CI. Usa `WebApplicationFactory` en memoria y modelos falsos; no usa la red.
- `--filter Category=Live`: necesita Ollama.
- `dotnet run --project capstone/evals/AiGateway.Evals -- all --threshold 0.6`: la suite de evals contra modelos reales (código de salida 1 por debajo del umbral). El Curso 2 la usa como compuerta de calidad en CI; el Curso 3 agrega datasets adversariales.

## Obtener un gateway completo

Si tu capstone no está terminado, genera la implementación de referencia:

```bash
dotnet run tools/lab.cs -- reference ../ai-gateway-reference
```

## Límites conocidos (a propósito; los retoman los siguientes cursos)

- API keys en la configuración, no identidad real → Curso 3 (tokens OAuth / OIDC, autorización por herramienta).
- Estado en memoria, una sola instancia → Curso 2.
- Sin Dockerfile, chart de Helm ni Terraform → Curso 2.
- Protecciones basadas en regex → Curso 3 (el red-teaming muestra sus límites).
