# CAPSTONE — AI Gateway

**English** · [Español](CAPSTONE.es.md)

The AI gateway is a .NET 10 ASP.NET Core service that sits between applications and model providers. Course 1 builds it. Course 2 deploys and operates it. Course 3 attacks and secures it. This file is the contract between the three courses: if you change an interface here, update this file.

## Architecture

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

## Repository layout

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

## HTTP interface

All `/v1/*` and `/mcp` routes need `Authorization: Bearer <key>` (or `X-Api-Key: <key>`). Errors are JSON `{"error": "..."}` or RFC 9457 problem details.

| Method & path | Body | Response | Notes |
|---|---|---|---|
| `GET /health/live` | — | `Healthy` | Liveness: process is up. No auth. |
| `GET /health/ready` | — | `Healthy` / `Degraded` / `Unhealthy` | Readiness: configuration usable. Does **not** call providers. No auth. |
| `POST /v1/chat` | `{ model?, messages:[{role,content}], temperature?, maxTokens?, useTools? }` | `{ model, content, finishReason, usage:{inputTokens,outputTokens,totalTokens,costUsd} }` | `model` is an alias (default `default`) |
| `POST /v1/chat/stream` | same as `/v1/chat` | `text/event-stream`: `data: {"delta":"…"}` … `event: done` | Server-Sent Events |
| `POST /v1/triage` | `{ text }` | `{ category, priority, summary, language, requiresHuman }` | Structured output |
| `POST /v1/rag/ask` | `{ question }` | `{ answer, citations:[{number,sourceId,heading}], invalidCitations, sourcesUsed }` | RAG over `data/handbook` |
| `POST /v1/agents/briefing` | `{ topic }` | `{ plan, draft, approved, rounds, feedback }` | Extension E1 |
| `GET /v1/usage` | — | `[{ clientId, model, requests, inputTokens, outputTokens, costUsd }]` | Caller's own usage only |
| `GET /v1/models` | — | `[{ alias, providers, models }]` | No endpoints or keys |
| `POST /mcp` | MCP JSON-RPC (Streamable HTTP, stateless) | MCP | Tools: `list_models`, `get_my_usage` |

Status codes: `400` invalid request / blocked by injection screen · `401` missing/invalid key · `402` monthly budget exhausted · `429` rate limited (+ `Retry-After`) · `501` a lab TODO not implemented yet · `502` structured output failed · `503` all providers failed.

## Configuration (environment variables)

Everything binds from the `Gateway` section. Use `__` for nesting in environment variables.

| Variable | Default | Purpose |
|---|---|---|
| `ASPNETCORE_URLS` | `http://localhost:5080` (launch profile) | Listen address. In containers use `http://+:8080` |
| `ASPNETCORE_ENVIRONMENT` | `Production` (`Development` via launch profile) | `Development` loads the demo client key |
| `Gateway__Providers__<name>__Type` | `ollama` | `ollama` \| `openai` \| `bedrock` |
| `Gateway__Providers__<name>__Endpoint` | `http://localhost:11434` (ollama) | Provider URL |
| `Gateway__Providers__<name>__Model` | see appsettings | Model id |
| `Gateway__Providers__<name>__ApiKey` | — | **Secret** (openai type) |
| `Gateway__Providers__<name>__Region` | `us-east-1` | Bedrock region (AWS credentials from the standard chain) |
| `Gateway__Providers__<name>__Thinking` | `false` | Ollama only: `false` asks thinking models (qwen3) not to reason unless the request sets `Reasoning` |
| `Gateway__Routes__<alias>__<i>` | `default=[local]`, `fast=[local-small, local]`, `resilient=[local, local-small]` | Ordered provider list per alias |
| `Gateway__EmbeddingProvider` | `local-embeddings` | Provider name used for embeddings |
| `Gateway__Prices__<i>__Model` / `__InputPerMillion` / `__OutputPerMillion` / `__CachedInputPerMillion` | local models = 0 | USD per million tokens |
| `Gateway__Clients__<i>__Id` / `__ApiKey` / `__RequestsPerMinute` / `__AllowedTools__<j>` / `__MonthlyBudgetUsd` | dev client in Development only | API clients. **ApiKey is a secret** |
| `Gateway__Cache__Enabled` / `__TtlSeconds` | `true` / `300` | Response cache (in-memory `IDistributedCache`; swap for Redis in Course 2) |
| `Gateway__Telemetry__LogContent` | `false` | Record prompt text in traces (keep off) |
| `OTEL_EXPORTER_OTLP_ENDPOINT` | — | Enables OTLP export of traces and metrics |
| `OTEL_SERVICE_NAME` | `ai-gateway` | Service name in telemetry |
| `Gateway__Rag__HandbookPath` / `__TopK` / `__MinScore` | `data/handbook` / `4` / `0.2` | RAG settings |
| `Gateway__Security__RedactPii` / `__BlockSuspectedInjection` | `true` / `true` | Guards |
| `Gateway__McpServerUrl` | — | Optional external MCP server whose tools are registered as `ext_*` |

The gateway **refuses to start** if a client's tool allowlist forms the lethal trifecta (see Module 10).

## Ports and dependencies

- Listens on **5080** locally (launch profile), or whatever `ASPNETCORE_URLS` says. Course 2's container image uses **8080**.
- Needs at least one reachable provider for chat. With the default config, that's Ollama on **11434** with `qwen3:1.7b` and `all-minilm` pulled.
- State is **in memory** (usage store, cache, vector index): fine for one instance. Course 2 replaces it with Redis and a database for multiple replicas: `IUsageStore` and `IDistributedCache` are the seams.

## Tests

- `dotnet test capstone/AiGateway.slnx --filter "Category!=Live"` — the offline suite. Must stay green in CI. Uses in-memory `WebApplicationFactory` and fake models; no network.
- `--filter Category=Live` — needs Ollama.
- `dotnet run --project capstone/evals/AiGateway.Evals -- all --threshold 0.6` — the eval suite against live models (exit code 1 below threshold). Course 2 runs it as a CI quality gate; Course 3 adds adversarial datasets.

## Getting a complete gateway

If your own capstone is not finished, generate the reference implementation:

```bash
dotnet run tools/lab.cs -- reference ../ai-gateway-reference
```

## Known limits (deliberate, picked up by later courses)

- API keys in configuration, not real identity → Course 3 (OAuth / OIDC tokens, per-tool authorization).
- In-memory state, single instance → Course 2.
- No Dockerfile, Helm chart or Terraform → Course 2.
- Regex-based guards → Course 3 (red-teaming shows their limits).
