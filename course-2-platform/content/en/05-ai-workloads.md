---
title: "5 · AI workloads"
module: M5
minutes: 330
---

# 5 · What is different about AI workloads

**English** · [Español](../es/05-ai-workloads.md)

## Warm-up

1. What must `terminationGracePeriodSeconds` be larger than?
2. In Gateway API, where do you set a per-route timeout?
3. A StatefulSet pod is deleted. What keeps its data?

<details><summary>Answers</summary>

1. The preStop sleep plus the app's drain time.
2. In the HTTPRoute rule: `timeouts.request`.
3. Its PersistentVolumeClaim, created from `volumeClaimTemplates`.

</details>

## Why this matters

A typical web request takes 50 ms. A model call takes 2 to 60 seconds, and a streamed answer keeps a connection open for minutes. Defaults built for web apps, such as 10–30 s proxy timeouts and 30 s shutdown grace periods, cut those requests mid-sentence. Models also need special hardware (GPUs), which is scarce and expensive, so the scheduler must place them carefully. And model files are gigabytes, so you download them once and keep them on a volume.

## Concepts

- **Server-Sent Events (SSE)**: the server keeps an HTTP response open and sends `data: {…}` lines as tokens are generated, ending with `data: [DONE]`. Every hop (Gateway, proxy, app) must neither buffer nor time it out.
- **Timeouts at every hop**: client → edge (HTTPRoute `timeouts.request`) → app → model provider. The *shortest* timeout wins. Write them down per hop.
- **Rollouts vs long requests**: a pod being replaced must be allowed to finish its longest stream. So drain time ≥ the longest request, and grace period > preStop + drain.
- **Extended resources**: nodes advertise countable devices (`nvidia.com/gpu: 4`). Pods claim them in `resources.limits`. They are whole numbers, never shared and never overcommitted. A **device plugin** (or, newer, a **DRA** driver) advertises them.
- **Taints and tolerations**: a taint on a node repels pods ("GPU nodes only for GPU work"). A toleration on a pod lets it in. Pair it with a **nodeSelector** or affinity so the GPU pod also *prefers* or *requires* those nodes: a toleration only allows, it does not attract.
- **DRA (Dynamic Resource Allocation)**: the newer model, GA in Kubernetes 1.34+. Pods request a **ResourceClaim** ("a GPU with ≥ 40 GB memory") instead of a plain count, and drivers pick and prepare a matching device. Concept only here: kind has no real GPUs.

<a id="lab-51"></a>

## Lab 5.1: streaming and long requests (2 h) ★ gate

Two experiments run against your manifest. The first is a 40-second model call through the edge. The second is a 25-second stream while `kubectl rollout restart` replaces every pod. Both fail with the starter. Fix the route timeout, the grace period, the drain and the preStop.

- **Predict:** with `timeouts.request: 10s`, what status code does the 40 s request get, and from whom: the gateway or Traefik?
- Mock headers make the experiment repeatable: `X-Mock-Latency-Ms: 40000` and `X-Mock-Stream-Delay-Ms: 1000`.

<a id="lab-52"></a>

## Lab 5.2: accelerator scheduling (1.5 h) ★

`course start 5.2` makes the node pretend it has one `example.com/gpu`, with the label and the taint a real GPU node pool would have. Your `inference` pod is Pending. Read its Events and fix the three causes. The checker then starts a second GPU pod, which must stay Pending with *Insufficient example.com/gpu*. This proves your pod really holds the device.

> `course reset 5.2` removes the fake GPU and the taint, because other labs need an untainted node.

<a id="lab-53"></a>

## Lab 5.3: a real local model (2 h, optional)

Run **Ollama** in the cluster as a StatefulSet, with the model directory on a PersistentVolume. A Job downloads `qwen2.5:0.5b` once. Then switch the gateway to `provider: ollama`. The checker deletes the Ollama pod and expects the model to still be there, with no second download.

- Needs about 2 GB of free RAM. The first answer on CPU takes a while, because the model has to load.
- This is also what the Course 1 gateway needs for the capstone swap (see CAPSTONE.md).

## Retrieval check

1. Name the hops that can time out a streamed chat request, from the client to the model.
2. Why must the drain time be at least as long as the longest stream?
3. What does a toleration do, and what does it *not* do?
4. Why are GPUs in `resources.limits` and not in a CPU-like "request less, burst more" pattern?
5. What does DRA add compared with `nvidia.com/gpu: 1`?
6. Why put model files on a PersistentVolume instead of in the image?

<details><summary>Answers</summary>

1. Client, edge Gateway/HTTPRoute, any proxy or load balancer, the gateway app, and the model provider call.
2. Otherwise a rollout kills the old pod while a client is still receiving tokens.
3. It allows a pod onto tainted nodes. It does not attract the pod there, so you need a nodeSelector or affinity for that.
4. Extended resources are whole devices that cannot be shared or overcommitted, so requests must equal limits.
5. Requests by attributes (memory, model, sharing), with drivers that allocate and prepare a specific device, instead of a bare count.
6. They are gigabytes. Baking them into the image makes every pull and rollout slow; a volume downloads them once and keeps them across restarts.

</details>

**Further reading:** [HTTPRoute timeouts](https://gateway-api.sigs.k8s.io/reference/api-types/httproute/#timeouts-optional) · [Taints and tolerations](https://kubernetes.io/docs/concepts/scheduling-eviction/taint-and-toleration/) · [Dynamic Resource Allocation](https://kubernetes.io/docs/concepts/scheduling-eviction/dynamic-resource-allocation/)
