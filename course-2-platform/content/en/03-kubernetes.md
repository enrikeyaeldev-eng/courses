---
title: "3 · Kubernetes fundamentals"
module: M3
minutes: 390
---

# 3 · Kubernetes fundamentals

**English** · [Español](../es/03-kubernetes.md)

## Warm-up

1. In Compose, how does one service find another?
2. What is a named volume for?
3. Which Dockerfile instruction decides the process a container runs?

<details><summary>Answers</summary>

1. By service name, which is a DNS name on the project network.
2. Data that must survive the container being recreated, such as a database.
3. `ENTRYPOINT` (plus `CMD` as its default arguments).

</details>

## Why this matters

Compose runs containers on *one* machine and does nothing when one dies at 3 a.m. **Kubernetes** runs them on many machines and constantly works to make reality match what you declared: "2 copies of the gateway, reachable at this name". That loop (*desired state → observe → correct*) is the idea behind everything in the rest of the course, including Helm, Argo CD and Terraform.

## Concepts

- **Cluster** = a **control plane** (the API server, the scheduler, and controllers that run the reconcile loops) + **nodes** (machines that run containers). You talk to the API server with `kubectl`. The course uses **kind** ("Kubernetes in Docker"): a real cluster whose nodes are Docker containers.
- **Pod**: the smallest unit, one or more containers sharing a network address. Pods are disposable.
- **Deployment**: "keep N identical pods running from this template". It creates a **ReplicaSet**, which creates the pods. Change the template, and it rolls out new pods gradually.
- **Labels and selectors**: key/value tags on objects. A Service or Deployment finds its pods by **selector**. If one letter is wrong, nothing matches, and nothing tells you.
- **Service**: a stable name and virtual IP in front of a changing set of pods (its **endpoints**). DNS: `<service>.<namespace>.svc.cluster.local`, or just `<service>` from the same namespace.
- **Namespace**: a folder for objects. Every lab gets its own (`lab-3-1`, …).
- **ConfigMap / Secret**: configuration you inject as environment variables or files. A Secret is only **base64-encoded, not encrypted**: anyone who can read Secrets in that namespace can read the value. Protect it with RBAC (permissions), and with encryption at rest on real clusters.

```mermaid
flowchart LR
  kubectl --> api[API server]
  api --> d[Deployment ai-gateway\nreplicas: 2] --> rs[ReplicaSet] --> p1[pod] & p2[pod]
  s[Service ai-gateway\nselector app=ai-gateway] -.endpoints.-> p1 & p2
```

**Debugging order, for life:** `kubectl get` (what state?) → `kubectl describe` (Events: *why*?) → `kubectl logs` (what did the app say?) → `kubectl get endpointslices` (is the Service connected?).

<a id="lab-31"></a>

## Lab 3.1: cluster and first deployment (2.5 h) ★

`course cluster up` creates the kind cluster and the local registry (≈2 min, once). Then `course start 3.1` and complete `deployment.yaml` and `service.yaml` for 2 gateway replicas in namespace `lab-3-1`.

- **Predict:** you delete one of the two pods with `kubectl delete pod …`. What happens within 10 seconds? Run it and watch with `kubectl get pods -w`.
- Reach the Service from your machine with `kubectl -n lab-3-1 port-forward svc/ai-gateway 8080:80`.

<a id="lab-32"></a>

## Lab 3.2: break-fix trio (2 h) ★ gate

Three services, three classic failures, all in `lab-3-2`. Do not read the YAML first: start from `kubectl get pods,svc,endpointslices -n lab-3-2` and work through the debugging order. Typical statuses: **ImagePullBackOff** (the image name or tag is wrong, or the registry is unreachable), **CrashLoopBackOff** (the app starts and exits; read `logs --previous`), and **Running but no traffic** (the selector does not match the labels). Fix all three and write `diagnosis.md`.

<a id="lab-33"></a>

## Lab 3.3: config and secrets (2 h) ★

Move the gateway's settings into a ConfigMap (`envFrom`), and its API key into a Secret created *imperatively* (`kubectl create secret generic …`), so the value never sits in a file you commit. The checker expects **401 without the key and 200 with it**.

- **Predict:** you edit the ConfigMap. Do the running pods see the new value? (Hint: environment variables are read at process start.)

## Retrieval check

1. What does a Deployment create, and what does that object create in turn?
2. A Service has no endpoints. What are the two most likely causes?
3. Which pod status means "the app keeps starting and exiting", and which command shows the logs of the *previous* run?
4. Why is a Kubernetes Secret not "secure" on its own?
5. How does a pod in namespace `a` reach Service `qdrant` in namespace `b`?
6. You changed a ConfigMap used through `envFrom`. What must happen before the app sees it?

<details><summary>Answers</summary>

1. A ReplicaSet, which creates the pods.
2. The selector does not match the pod labels, or the pods are not Ready.
3. CrashLoopBackOff; `kubectl logs <pod> --previous`.
4. It is only base64-encoded. Anyone who can read it via the API, or who can read etcd without encryption at rest, gets the value.
5. `http://qdrant.b.svc.cluster.local:<port>` (or `qdrant.b`).
6. The pods must restart (`kubectl rollout restart deploy/…`). Helm and Kustomize automate this with a checksum or a hash suffix.

</details>

**Further reading:** [Kubernetes concepts: workloads](https://kubernetes.io/docs/concepts/workloads/) · [Debug pods](https://kubernetes.io/docs/tasks/debug/debug-application/debug-pods/)
