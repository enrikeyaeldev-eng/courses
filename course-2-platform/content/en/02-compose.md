---
title: "2 · Compose"
module: M2
minutes: 180
---

# 2 · Docker Compose: the whole AI stack on your laptop

**English** · [Español](../es/02-compose.md)

## Warm-up

1. In a multi-stage Dockerfile, which stage's files end up in the final image?
2. What does `docker logs` show that `docker ps -a` does not?
3. Why should you never deploy `:latest`?

<details><summary>Answers</summary>

1. Only the files the final stage copies in (`COPY --from=build …`) plus its base image.
2. The process's stdout/stderr, meaning the actual error message. `ps -a` only shows the state and exit code.
3. It is a movable tag, so you cannot tell (or reproduce) which code runs.

</details>

## Why this matters

An AI gateway never runs alone. It needs a vector database for retrieval (RAG), and you want traces and metrics from day one. **Docker Compose** describes several containers, their network, their storage and their start order in one YAML file. It is the fastest way to get the whole stack running locally, and the same ideas (service names, health, volumes) carry straight into Kubernetes.

## Concepts

- **Service**: one container definition (image, env, ports, volumes). Compose puts all services on one **project network**, where *the service name is the DNS name*: the gateway reaches Qdrant at `http://qdrant:6333`, never at `localhost` (inside a container, `localhost` means that container itself).
- **`ports: "8080:8080"`**: `HOST:CONTAINER`. This only matters for *you* reaching a service from your machine. Services reach each other on the container port, with no mapping needed.
- **Named volume**: storage managed by Docker that survives `docker compose down` (but not `down -v`). Use it for databases.
- **Healthcheck + `depends_on: condition: service_healthy`**: start the gateway only when Qdrant really answers, not merely when its container has started.
- **otel-lgtm**: one container holding an OpenTelemetry collector, Prometheus (metrics), Tempo (traces), Loki (logs) and Grafana. It is ideal for learning, but not for production.

```mermaid
flowchart LR
  you((you)) -- localhost:8080 --> gw[gateway]
  gw -- http://qdrant:6333 --> q[(qdrant\nnamed volume)]
  gw -- OTLP lgtm:4317 --> l[lgtm\nGrafana :3000]
  you -- localhost:3000 --> l
```

<a id="lab-21"></a>

## Lab 2.1: the local AI stack (2 h) ★ gate

`course start 2.1` and complete `workspace/2.1/compose.yaml`: Qdrant with a named volume and a healthcheck, the LGTM stack, and the gateway wired to both. It should start only when Qdrant is healthy.

- **Predict:** you run `docker compose down` and then `up` again. Is the RAG document you stored still there? And after `down -v`?
- The checker stores a document, restarts the stack, queries it again, and looks for your request's **trace** in Tempo.
- Afterwards, open Grafana at http://localhost:3000 → Explore → Tempo and click through one trace. You will do this "for real" in Module 10.

<a id="lab-22"></a>

## Lab 2.2: break-fix (1 h) ★

A teammate's `compose.yaml` "works on their machine". Here it does not: the gateway is unreachable, and once you fix that, RAG fails. Find both faults with `docker compose ps`, `docker compose logs gateway` and `curl`. Then explain each fault in one sentence in `diagnosis.md`.

## Retrieval check

1. Inside the gateway container, why does `http://localhost:6333` fail, and what is the right URL?
2. In `ports: "8081:8080"`, which number is on your machine?
3. What is the difference between `depends_on: [qdrant]` and `depends_on: { qdrant: { condition: service_healthy } }`?
4. Which command deletes named volumes, and when would you use it on purpose?
5. Which three signals does the LGTM stack collect, and which component stores each one?

<details><summary>Answers</summary>

1. `localhost` is the gateway container itself. Use the service name: `http://qdrant:6333`.
2. 8081 (host:container).
3. The first only waits for the container to *start*. The second waits until its healthcheck passes.
4. `docker compose down -v`, when you want a truly clean start (for example, a corrupted local database).
5. Metrics → Prometheus, traces → Tempo, logs → Loki, all shown in Grafana.

</details>

**Further reading:** [Compose file reference: depends_on](https://docs.docker.com/reference/compose-file/services/#depends_on) · [Networking in Compose](https://docs.docker.com/compose/how-tos/networking/)
