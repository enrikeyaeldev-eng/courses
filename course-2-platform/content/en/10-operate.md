---
title: "10 · Operating it"
module: M10
minutes: 450
---

# 10 · Operating it: telemetry, golden signals, safe releases, incidents

**English** · [Español](../es/10-operate.md)

## Warm-up (interleaved on purpose)

1. A pod is Running, not Ready, and has 0 restarts. Which probe is failing?
2. Which Helm 4 command undoes the last upgrade?
3. Which GitLab CI keyword gives a deploy job a play button?
4. Where does Compose's otel-lgtm stack keep traces?

<details><summary>Answers</summary>

1. Readiness.
2. `helm rollback <release>` (to the previous revision).
3. `when: manual` (inside a rule).
4. In Tempo.

</details>

## Why this matters

A gateway that "is up" can still be slow, failing for one model, or quietly burning money on tokens. **Observability** means you can answer new questions about the running system from its outputs, without shipping new code: *Which requests are slow? Since when? What did this one call cost?* Then you make releases boring, and you practise incidents before they happen.

## Concepts

- **Three signals**: **metrics** (cheap numbers over time: rates, latencies, costs), **traces** (one request's path, with timing for each step: a *span* per step), and **logs** (events with detail). **OpenTelemetry (OTel)** is the vendor-neutral standard for producing all three. The gateway exports them over **OTLP** when `OTEL_EXPORTER_OTLP_ENDPOINT` is set.
- **GenAI semantic conventions**: OTel's standard names for model calls: `gen_ai.client.operation.duration`, `gen_ai.client.token.usage`, and span attributes such as `gen_ai.request.model`. Use them, and dashboards and tools understand your data. The gateway adds `gateway.cost` (USD) and `gateway.llm.requests{outcome}`.
- **Golden signals**: **traffic** (requests/s), **errors** (error ratio), **latency** (p95, not the average), and **saturation** (how full: CPU, memory, queue). For AI, add **cost per hour** and **tokens per request**.
- **PromQL** basics: `rate(counter[5m])` is per-second growth; `sum by (label) (…)` aggregates; `histogram_quantile(0.95, sum by (le) (rate(x_bucket[5m])))` is p95. A **recording rule** saves a query under a name; an **alerting rule** fires when an expression stays true `for:` a while. **promtool** unit-tests them with synthetic series.
- **Safe rollouts**: more than one replica, `maxUnavailable: 0` / `maxSurge: 1`, readiness, a preStop sleep, and `minReadySeconds`. A **PodDisruptionBudget** limits *voluntary* disruptions (drains, upgrades). Roll back fast, and investigate after.
- **Incidents**: restore service first, then find the root causes. A **blameless** write-up asks what the *system* allowed, and ends with action items that prevent the fault or detect it earlier.

```mermaid
flowchart LR
  gw[gateway pods] -- OTLP :4317 --> col[OTel collector]
  subgraph lgtm[observability namespace: otel-lgtm]
    col --> prom[(Prometheus\nmetrics)] & tempo[(Tempo\ntraces)] & loki[(Loki\nlogs)]
    graf[Grafana :3300]
  end
  prom & tempo & loki --> graf
```

<a id="lab-101"></a>

## Lab 10.1: telemetry (2 h) ★

Point release `lab101` at the in-cluster collector, send traffic (some requests fail on purpose, via `X-Mock-Fail`), and find **one failed request's trace** in Grafana (http://localhost:3300 → Explore → Tempo). Paste its trace ID in `trace-id.txt`.

- **Predict:** in the failed trace, which span has the error status, and does it have token counts?

<a id="lab-102"></a>

## Lab 10.2: golden signals and a cost alert (2 h) ★ gate

Write recording rules for the error ratio, p95 latency and cost per hour, plus two alerts, and unit-test the cost alert (firing *and* quiet). The checker also runs its own hidden tests against your rules with known data, and your queries against live data.

<a id="lab-103"></a>

## Lab 10.3: safe rollouts (1.5 h) ★

The checker installs your values, sends traffic through an upgrade (it expects 0 errors), evicts pods like a node drain, ships a release that never becomes ready, and finally runs your one-line rollback.

<a id="lab-104"></a>

## Lab 10.4: game day (2 h) ★

A page arrives: "chat and document search are down since the 02:50 deploy." There are four independent faults, and each one hides the next. Restore service with `kubectl` only, keeping timestamped notes. Then write a blameless `incident.md`: summary, impact, timeline, one root cause per fault (with the command that proved it), and action items.

## Retrieval check

1. Why p95 and not the average latency?
2. Write the PromQL for the 5xx error ratio of the standard HTTP metric `http_server_request_duration_seconds_count` (label `http_response_status_code`), per `service_name`.
3. What is `for: 10m` on an alert for?
4. What does a PodDisruptionBudget protect against, and what does it not?
5. Which telemetry signal would you open first for "*this one* customer request was slow"?
6. What makes an incident summary blameless?

<details><summary>Answers</summary>

1. The average hides the slow tail that users feel; p95 says "1 in 20 requests is slower than this".
2. `sum by (service_name) (rate(http_server_request_duration_seconds_count{http_response_status_code=~"5.."}[5m])) / sum by (service_name) (rate(http_server_request_duration_seconds_count[5m]))`: errors over all requests, both as rates over the same window, summed per service.
3. To fire only if the condition persists, which avoids pages for short blips.
4. Voluntary disruptions (drains, evictions, cluster upgrades). It does not protect against crashes or node failures.
5. Traces: search for that request's trace and see which span took the time.
6. It describes what the system allowed and how to change the system, not who made a mistake.

</details>

**Further reading:** [OpenTelemetry GenAI semantic conventions](https://opentelemetry.io/docs/specs/semconv/gen-ai/) · [Prometheus: querying basics](https://prometheus.io/docs/prometheus/latest/querying/basics/) · [Google SRE book: monitoring distributed systems](https://sre.google/sre-book/monitoring-distributed-systems/) · [promtool unit tests](https://prometheus.io/docs/prometheus/latest/configuration/unit_testing_rules/)
