# Capstone contract: the AI gateway on the platform

**English** · [Español](CAPSTONE.es.md)

The three courses share one service. Course 1 builds it (`course-1-ai-engineering/capstone`). This course ships and runs it, with a ready-made, simpler gateway in `gateway/` so that you never depend on having finished Course 1. Course 3 attacks and secures it. This file is the contract between the platform (the chart, the pipelines, the checkers) and *any* gateway you put on it.

## What the platform expects from a gateway

| Need | This course's `gateway/` | Course 1 gateway | How the platform adapts |
|---|---|---|---|
| Container image | `gateway/Dockerfile` | none in Course 1 → `platform/course1/Dockerfile` | the build context differs, nothing else |
| HTTP port | 8080 | 8080 (`ASPNETCORE_URLS=http://+:8080` in the Dockerfile) | none |
| Liveness | `GET /healthz` (alias `/health/live`) | `GET /health/live` | `probes.*.path` values |
| Readiness | `GET /readyz` (alias `/health/ready`); 503 while draining or if the model/vector DB is down | `GET /health/ready` (Healthy/Degraded = 200) | `probes.readiness.path` |
| Chat | `POST /v1/chat/completions` (OpenAI shape, `stream: true` → SSE) | `POST /v1/chat` (+ `/v1/chat/stream`) | `tests.chatPath`; the checkers try `/v1/chat/completions` and fall back to `/v1/chat` |
| Auth | `Authorization: Bearer <key>` on `/v1/*` when `Gateway__ApiKey` is set | `Authorization: Bearer <key>` or `X-Api-Key`, keys in `Gateway__Clients__N__ApiKey` | the chart maps a Secret to the right variable (see `values-course1.yaml`) |
| Model | `mock` by default (deterministic, free), `ollama` optional | Ollama (or OpenAI/Bedrock) required | lab 5.3 provides in-cluster Ollama |
| Telemetry | OTLP when `OTEL_EXPORTER_OTLP_ENDPOINT` is set; `OTEL_SERVICE_NAME` | same variables | `otel.endpoint`, `otel.serviceName` |
| Metrics both emit | `gateway.tokens`, `gateway.cost` (USD) → Prometheus `gateway_tokens_total`, `gateway_cost_USD_total` | same names | the capstone checks `gateway_tokens_total` |
| Graceful shutdown | readiness flips on SIGTERM, drains for `Gateway__ShutdownTimeoutSeconds` | ASP.NET Core default host shutdown | `preStopSleepSeconds`, `terminationGracePeriodSeconds` |

This course's gateway also has things that exist only for teaching: `X-Mock-Latency-Ms`, `X-Mock-Stream-Delay-Ms` and `X-Mock-Fail` request headers, and `Chaos__StartupDelaySeconds`, `Chaos__FailReadiness` and `Chaos__AllocateMb` settings. Do not rely on them outside the labs.

### This course's gateway: endpoints

| Method & path | Notes |
|---|---|
| `GET /` | service info |
| `GET /healthz`, `/health/live` | process alive; no dependencies checked |
| `GET /readyz`, `/health/ready` | `{"status":"ready"}`, or 503 with `problems` (draining, model, vector_store, chaos) |
| `GET /version` | `{version, commit, provider, model}` |
| `POST /v1/chat/completions` | `{model?, messages:[{role,content}], stream?}` → OpenAI-shaped response or SSE ending in `data: [DONE]` |
| `POST /v1/rag/documents` | `{documents:[{id,text}]}` → stored in Qdrant (needs `VectorStore__Url`) |
| `POST /v1/rag/query` | `{query, top_k?}` → `{matches:[{id,score,text}]}` |

Configuration: `Gateway__Provider` (`mock`|`ollama`), `Gateway__DefaultModel`, `Gateway__ApiKey`, `Gateway__ShutdownTimeoutSeconds`, `Mock__LatencyMs`, `Ollama__BaseUrl`, `Ollama__ChatModel`, `VectorStore__Url`, `OTEL_*`. The Helm chart in `platform/charts/ai-gateway` maps its values to these.

## Swap in your Course 1 gateway

Do this after the capstone (lab 12.1) passes with the ready-made gateway. It takes about 1–2 hours.

1. **Ollama with the Course 1 models.** Do lab 5.3 (in-cluster Ollama), then pull the models Course 1 uses:

   ```bash
   kubectl -n ollama exec ollama-0 -- ollama pull qwen3:0.6b
   ```

   ```bash
   kubectl -n ollama exec ollama-0 -- ollama pull all-minilm
   ```

2. **Put your gateway in the capstone repo.** In `workspace/12.1/`, replace the contents of `gateway/` with your Course 1 `capstone/` folder (keep the folder name `gateway/`), and add a `.dockerignore` there with `**/bin`, `**/obj` and `**/TestResults`. Copy the Dockerfile in:

   ```bash
   cp "$COURSE_ROOT/platform/course1/Dockerfile" gateway/Dockerfile && cp "$COURSE_ROOT/platform/course1/values-course1.yaml" .
   ```

3. **Change three jobs in `.gitlab-ci.yml`:**
   - `unit-tests`: `dotnet test` on `gateway/tests/AiGateway.Tests` (and the cache key on its `.csproj` files and `Directory.Packages.props`).
   - `deploy`: add `-f values-course1.yaml`, and drop the `--set` flags that conflict with it.
   - `smoke`: call `$EDGE/v1/chat` instead of `/v1/chat/completions`.
4. Run the pipeline and `course check 12.1`. The checkers fall back to `/v1/chat`, and they look for `gateway_tokens_total`, which both gateways emit.

**Known differences you will hit, and why they are good lessons:**

- The Course 1 gateway keeps its usage, cache and vector index **in memory**. With 2 replicas, each pod has its own copy, so the same client can see different usage numbers. Course 1's `IUsageStore` and `IDistributedCache` are the seams for Redis; that is the natural next step after this course.
- Its readiness check does **not** call the model provider, so a pod is Ready even while Ollama is still loading. Expect slow first answers, and keep the HTTPRoute timeout at 120 s or more.
- Its image is larger (it uses the chiseled `-extra` runtime, because the app needs ICU globalization data).

## Course 3

Course 3 attacks and hardens this same platform: the chart, the guardrails in `platform/guardrails/`, the pipeline gates and the telemetry are its targets and its tools. Keep the contract above stable: if you change an endpoint or a variable, update this file and the chart together.
