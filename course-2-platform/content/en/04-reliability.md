---
title: "4 · Reliability"
module: M4
minutes: 420
---

# 4 · Reliability: probes, shutdown, resources, state and the edge

**English** · [Español](../es/04-reliability.md)

## Warm-up

1. Why should `dotnet restore` run before `COPY . .` in a Dockerfile?
2. What is the first command in the Kubernetes debugging order, and what is the second?
3. Your Service has no endpoints but the pods are Running. What do you check?

<details><summary>Answers</summary>

1. To keep the slow restore layer cached across code changes.
2. `kubectl get`, then `kubectl describe` (Events).
3. Whether the pods are Ready, and whether the Service selector matches the pod labels.

</details>

## Why this matters

A demo works when nothing goes wrong. Production is mostly about the moments when something does: a slow start, a deploy, a node drained for maintenance, a memory spike, a database pod moved to another node. This module gives the gateway the four things that turn those moments into non-events. It also puts it behind a real entry point, the **Gateway API**, which replaces the retired ingress-nginx.

## Concepts

**Three probes, three questions** (each one is an HTTP call the kubelet makes):

| Probe | Question | On failure | Gateway path |
|---|---|---|---|
| startup | "Has it finished starting?" | keep waiting, up to `failureThreshold × periodSeconds` | `/healthz` |
| readiness | "Should it get traffic *now*?" | removed from Service endpoints (no restart) | `/readyz` (also checks the model and the vector DB) |
| liveness | "Is it stuck beyond repair?" | container restarted | `/healthz` (never check dependencies here!) |

**Graceful shutdown.** When a pod is deleted, two things happen *at the same time*: it is removed from the endpoints, and it gets SIGTERM. A short **preStop sleep** keeps it serving until the routers have caught up. The app then stops accepting new requests and finishes the open ones (**drain**). Everything must fit inside `terminationGracePeriodSeconds`, or the pod is killed (SIGKILL).

**Requests and limits.** A **request** is what the scheduler reserves on a node, and what the HorizontalPodAutoscaler (HPA) measures utilisation against. A **limit** is a hard ceiling: going over the *memory* limit kills the container (OOMKilled). This course sets memory limits and no CPU limit, because CPU limits throttle latency-sensitive services.

**StatefulSet.** Pods with stable names (`qdrant-0`) and one **PersistentVolumeClaim** each (from `volumeClaimTemplates`), which stays when the pod is deleted.

**Gateway API.** A cluster's front door, split by role: the platform team owns the **Gateway** (listeners and ports), and app teams own **HTTPRoutes** (hostnames, paths, backends, timeouts). The course uses Traefik as the implementation. ingress-nginx was retired in March 2026, and Gateway API is its successor.

```mermaid
sequenceDiagram
  participant K as Kubernetes
  participant E as Endpoints/Gateway
  participant P as Pod
  K->>E: remove pod from endpoints
  K->>P: preStop: sleep 5s
  Note over P: still serving while routers update
  K->>P: SIGTERM
  P->>P: readiness=false, finish open requests (drain)
  P-->>K: exit 0 (before grace period ends)
```

<a id="lab-41"></a>

## Lab 4.1: probes and graceful shutdown (2 h) ★ gate

The gateway is configured to take 25 s to start (`Chaos__StartupDelaySeconds`). With the starter's probes, it is killed before it is ever ready. Add a startup probe with enough budget, readiness and liveness on the right paths, a preStop sleep, and a grace period larger than preStop + drain.

- **Predict:** with only a liveness probe (`initialDelaySeconds: 5`, `failureThreshold: 3`, `periodSeconds: 5`), how many seconds does a 25-second start survive?

<a id="lab-42"></a>

## Lab 4.2: resources and autoscaling (2 h) ★

Set requests and a memory limit, then add an HPA from 2 to 5 replicas at 70 % CPU. The metrics-server add-on provides the numbers (`kubectl top pods`).

<a id="lab-43"></a>

## Lab 4.3: a stateful vector database (1.5 h) ★

Run Qdrant as a StatefulSet with a headless Service and a volume per pod. The checker stores a document, deletes `qdrant-0` and checks that the document is still there.

<a id="lab-44"></a>

## Lab 4.4: Gateway API (1.5 h) ★ gate

Write the shared `Gateway` (listener on port 8000 in namespace `gateway-system`) and an `HTTPRoute` for `lab44.localhost`. Traffic enters at `http://localhost:8088`. Test it with `curl -H 'Host: lab44.localhost' http://127.0.0.1:8088/healthz`. (Browsers resolve `*.localhost` to your machine, so http://lab44.localhost:8088 works there too.)

- `kubectl describe httproute …` → the conditions **Accepted** and **ResolvedRefs** tell you whether the route is attached and whether the backend exists.

## Retrieval check

1. Which probe should *never* check the database, and why?
2. What happens to a pod whose readiness probe fails? And one whose liveness probe fails?
3. Put these in order and say what each one is for: SIGTERM, preStop, removal from endpoints, SIGKILL.
4. What does the HPA divide by to get "70 % CPU"?
5. What survives when you delete `qdrant-0`, and why?
6. Who owns the Gateway and who owns HTTPRoutes, in the Gateway API's role model?
7. Your route shows `ResolvedRefs: False`. What is wrong?

<details><summary>Answers</summary>

1. Liveness. If the database is down, restarting every gateway pod fixes nothing and turns one outage into two.
2. Readiness failure: removed from endpoints, no restart. Liveness failure: the container is restarted.
3. Removal from endpoints and preStop start together; preStop runs to the end, then SIGTERM triggers the drain, and SIGKILL comes only if the grace period runs out.
4. The pods' CPU **request**.
5. The PersistentVolumeClaim `data-qdrant-0` and its volume. The StatefulSet re-creates the pod with the same name, and that pod re-attaches the volume.
6. The platform team owns the Gateway; application teams own their HTTPRoutes.
7. The backend reference is wrong: no such Service, or the wrong port (it must be the *Service* port).

</details>

**Further reading:** [Configure liveness, readiness and startup probes](https://kubernetes.io/docs/tasks/configure-pod-container/configure-liveness-readiness-startup-probes/) · [Gateway API concepts](https://gateway-api.sigs.k8s.io/docs/concepts/api-overview/)
