# Module 06 — Gateway core: routing, fallback, rate limiting, caching

**English** · [Español](README.es.md)

**Time:** ~7 h (three sessions) · **Steps:** 06.1 fallback (≈2.5 h) · 06.2 per-client rate limiting (≈2 h) · 06.3 cache policy (≈1.5 h)

## Warm-up

1. What does `ModelRouter.Resolve("fast")` return, and in what order? 2. Why must third-party MCP tools be marked untrusted? 3. Is `Temperature = 0` enough to make outputs identical? Why not?

## Why it matters

These are the features that make a gateway worth having. Without them, every team re-implements retries, gets throttled, and pays twice for the same answer. They're also the features Course 2 load-tests and Course 3 attacks.

## Predict first

1. Provider A returns HTTP 400 "invalid request". Should the gateway try provider B?
2. Two different customers ask the exact same question at temperature 0. Can the second one get the first one's cached answer?

## Concepts

### Fallback: only on *transient* failures

```mermaid
flowchart TD
  R[Request] --> A{Provider 1}
  A -- OK --> Done[Response]
  A -- transient: no connection, 408, 429, 5xx, timeout --> B{Provider 2}
  A -- client error: 400, 401, 404, bad args --> Fail[Fail fast]
  B -- OK --> Done
  B -- transient --> All[AllProvidersFailedException → 503]
```

A 400 will fail everywhere. Retrying it elsewhere just multiplies cost and latency. The caller cancelling is not a failure either: stop immediately. Streaming can only fall back **before the first chunk** has been sent (read the provided `GetStreamingResponseAsync`).

Fallbacks change *which model* answered. Log it, and evaluate the fallback model too (Module 09). "It answered" is not the same as "it answered well".

### Rate limiting

ASP.NET Core has a built-in rate limiter (`System.Threading.RateLimiting`). A **token bucket** holds *N* tokens, and each request takes one. Tokens refill at a steady rate. You get short bursts up to *N* and a sustained average equal to the refill rate. **Partition** by client so one noisy team can't starve the others. Reject with **429** plus a **`Retry-After`** header: well-behaved clients back off exactly that long.

Real gateways also limit **tokens per minute**, not just requests, because one request can cost 100× another. That's a good extension once Module 07 tracks tokens.

### Caching

`DistributedCachingChatClient` (MEAI) hashes the messages and options into a key and stores responses in any `IDistributedCache` (memory here, Redis in Course 2). The hard part is the **policy**:

- Cache only deterministic requests (temperature 0). People who ask for temperature 0.8 *want* variety.
- Never cache tool-using requests: the answer depends on the outside world (time, prices).
- Never cache across clients. A shared cache that returns team A's answer to team B is a **data leak**. The provided `PolicyCachingChatClient` adds the client id to the key; your `CachePolicy` decides *whether* to cache.
- Let callers opt out per request.

**Semantic caching** (cache by meaning, using embeddings) raises the hit rate but returns *wrong* answers when two questions look similar but aren't ("refund policy for Mexico" vs "…for Canada"). Treat it as an optimization you must evaluate, not a default.

## Lab

- **06.1** `Routing/FallbackChatClient.cs` — `IsTransient` and `GetResponseAsync`.
- **06.2** `Routing/RateLimitPolicy.cs` — return a token-bucket partition per client (the starter has no limit at all).
- **06.3** `Routing/CachePolicy.cs` — the four rules.

```bash
dotnet run tools/lab.cs -- check 06
```

### See it live

```bash
# Fallback: stop Ollama's model mid-test, or point "local-small" at a wrong port, then call the "resilient" alias:
export Gateway__Providers__local__Endpoint=http://localhost:9999   # broken on purpose
dotnet run --project capstone/src/AiGateway
curl -s localhost:5080/v1/chat -H "Authorization: Bearer dev-key-change-me" -H "Content-Type: application/json" \
  -d '{"model":"resilient","messages":[{"role":"user","content":"hi /no_think"}]}'
# The log shows a warning for "local", and the answer comes from qwen3:0.6b.
```

Rate limit: the dev client allows 30 requests/minute. Send 35 quickly (`for i in $(seq 35); do curl -s -o /dev/null -w "%{http_code} " …; done`) and watch for `429`.

## Agent drill 06

Ask your agent: *"Add a per-client token budget per minute to the rate limiter."* Review it with the Module 11 checklist (it's in `solutions/11.1/AGENTS.md` if you want a preview). The usual failure: it counts tokens *after* the call, so one huge request still goes through. Is that acceptable? Write down your decision and the reason.

## Retrieval check and flashcards

- Answer the questions in [quiz.md](quiz.md) from memory before opening the answers (or use the quiz on the course website).
- Add this module's flashcards: in Anki, search `tag:m06` in the imported deck and unsuspend, or review them on the website.
- Next session, start with the warm-up questions of the next module: they revisit this one.

## Going further

- Rate limiting middleware in ASP.NET Core: https://learn.microsoft.com/aspnet/core/performance/rate-limit
- MEAI caching: https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai#caching
