# Module 07 — Observability, cost tracking and secrets

**English** · [Español](README.es.md)

**Time:** ~4 h (two sessions) · **Steps:** 07.1 usage and cost tracking (≈2 h) · 07.2 telemetry privacy and secret redaction (≈1.5 h)

## Warm-up

1. Which failures trigger fallback? 2. Why is the cache keyed per client? 3. *Interleaved:* a test expects the model to say exactly "Hello, Ana!". What is wrong with that test? (Module 01.)

## Why it matters

"Costs doubled last week. Which team, which model, and why?" If your gateway can't answer that in a minute, it isn't production-ready. Observability (traces, metrics, logs) answers *what happened*. Cost tracking answers *who pays*. Doing both without leaking prompts or keys is the hard part.

## Predict first

The gateway caches a response and serves it 100 times. How many times should that client be billed?

## Concepts

### Where usage tracking sits

```
request → OpenTelemetry → cache → usage tracking → PII redaction → fallback → provider
```

Usage tracking is **inside** the cache, so it only sees real provider calls: cache hits cost nothing (answer to "predict first": once). It is **outside** fallback, so it records the model that actually answered (`response.ModelId`).

A `DelegatingChatClient` forwards everything to the inner client. Override only what you need. For streaming, keep the updates and combine them at the end with `updates.ToChatResponse()`: usage arrives in the final update.

### OpenTelemetry in 5 minutes

- **Traces**: a tree of **spans** (timed operations) per request: HTTP request → chat call → provider HTTP call.
- **Metrics**: numbers aggregated over time: requests/s, tokens/min, cost/day, latency percentiles.
- **Logs**: events, correlated with traces by trace id.
- `UseOpenTelemetry()` in MEAI emits spans and metrics with the **GenAI semantic conventions** (`gen_ai.request.model`, `gen_ai.usage.input_tokens`, …). These conventions are still marked *Development* (not stable) and moved to their own repository in 2026, so attribute names can change. Pin your dashboards to the version you tested.
- The gateway adds its own meter, `AiGateway`, with `gateway.tokens` and `gateway.cost` counters tagged by client and model.

See it with a free local dashboard: the .NET Aspire dashboard runs standalone in Docker:

```bash
docker run --rm -it -p 18888:18888 -p 4317:18889 mcr.microsoft.com/dotnet/aspire-dashboard:latest
export OTEL_EXPORTER_OTLP_ENDPOINT=http://localhost:4317
dotnet run --project capstone/src/AiGateway
```

Open http://localhost:18888 (the login token is printed in the container log), send a few chats, and find the `chat qwen3:1.7b` spans. (Docker is optional here; Course 2 uses it for everything.)

### Don't log the prompt

`EnableSensitiveData = true` records full prompts and responses in spans. Traces are kept for weeks and read by many people and tools, and prompts contain names, emails and contracts. Default **off**; turn it on only temporarily, in development. The starter turns it on: that's step 07.2.

### Secrets

- Never in `appsettings.json` or Git. Locally use environment variables or `dotnet user-secrets set "Gateway:Providers:cloud:ApiKey" "…"`. In production use a secret store: AWS Secrets Manager or Azure Key Vault (Course 2 wires one).
- Logs and error messages leak secrets ("401 for key sk-…"). `SecretRedactor` masks configured keys and common key formats. The gateway's error handler runs every message through it.
- Rotate keys, and give each client its own key, so you can revoke one without breaking the others.

## Lab

- **07.1** `Observability/UsageTrackingChatClient.cs` — record usage for normal and streaming calls, and update the counters.
- **07.2** `Observability/GatewayTelemetry.cs` (one line, but the test proves it matters) and `Observability/SecretRedactor.cs`.

```bash
dotnet run tools/lab.cs -- check 07
```

Then `curl -s localhost:5080/v1/usage -H "Authorization: Bearer dev-key-change-me"` after a few chats.

## Agent drill 07

Ask your agent to *"add a daily cost report endpoint"*. Review it specifically for: data scoping (can client A see client B?), whether it logs prompt text, and whether cost uses `decimal`. Discard afterwards.

## Retrieval check and flashcards

- Answer the questions in [quiz.md](quiz.md) from memory before opening the answers (or use the quiz on the course website).
- Add this module's flashcards: in Anki, search `tag:m07` in the imported deck and unsuspend, or review them on the website.
- Next session, start with the warm-up questions of the next module: they revisit this one.

## Going further

- MEAI telemetry: https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai#telemetry
- OpenTelemetry GenAI semantic conventions: https://opentelemetry.io/docs/specs/semconv/gen-ai/
