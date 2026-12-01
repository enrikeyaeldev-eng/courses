---
title: "6 · Packaging and delivery"
module: M6
minutes: 510
---

# 6 · Packaging and delivery: Helm, Kustomize, kapp, Argo CD

**English** · [Español](../es/06-packaging.md)

## Warm-up

1. Which probe removes a pod from traffic without restarting it?
2. What does a taint do to pods that do not tolerate it?
3. What does `maxUnavailable: 0` mean during a rollout? (You will meet it again in Module 10.)

<details><summary>Answers</summary>

1. Readiness.
2. They are not scheduled on that node (NoSchedule).
3. No ready pod is removed until its replacement is ready.

</details>

## Why this matters

By now the gateway needs a Deployment, a Service, an HTTPRoute, maybe an HPA and a PDB, and a different version of each for dev and prod. Copy-pasting YAML per environment drifts within a week. This module gives you the two mainstream ways to describe the app once and vary it safely (**Helm** templates, **Kustomize** overlays). It also covers two ways to *apply* it: **kapp**, which treats a set of files as one application, and **Argo CD**, which keeps the cluster equal to what is in Git or a registry (GitOps).

## Concepts

- **Helm chart**: templates plus `values.yaml` (defaults). `helm install/upgrade` renders the templates with your values and creates a **release** with numbered **revisions**, so you can `helm rollback`. `helm lint`, `helm template` (render locally), and `helm test` (run the chart's test pods) are your feedback loop.
- **Helm 4** (current): it uses server-side apply by default; `--rollback-on-failure` replaces `--atomic`; and `--wait` now picks a strategy (`--wait` alone = `watcher`). Helm 3 receives security fixes until February 2027.
- **Values are an API.** Every value you expose is a promise. Prefer few, meaningful values (`route.hostname`) over exposing raw YAML.
- **Kustomize** (built into `kubectl -k`): a plain-YAML **base** plus **overlays** that patch it per environment. There are no templates. Generators add a content-hash suffix to ConfigMaps, so a config change rolls the pods automatically.
- **kapp** (Carvel): `kapp deploy -a app -f dir/` shows a diff, waits for readiness and **deletes objects you removed from the files**, which `kubectl apply` never does.
- **GitOps / Argo CD**: a controller in the cluster pulls the desired state (from Git or an OCI registry) and syncs it. With `selfHeal`, manual changes are reverted. Argo CD runs in about 60 % of the clusters in the CNCF's 2025 user survey.

```mermaid
flowchart LR
  subgraph Helm
    v[values-prod.yaml] --> t[templates] --> r1[rendered YAML]
  end
  subgraph Kustomize
    b[base/] --> o[overlays/prod\npatches] --> r2[rendered YAML]
  end
  r1 & r2 --> apply{{kubectl / helm / kapp / Argo CD}} --> cluster[(cluster)]
```

<a id="lab-61"></a>

## Lab 6.1: a Helm chart for the gateway (3 h) ★ gate

The starter chart works but is hard-coded. Make `replicaCount`, the image (tag *or* digest, defaulting to the chart's `appVersion`) and the probes configurable, and write the HTTPRoute template. Your fastest loop needs no cluster: `helm template t ./ai-gateway --set … | less`. Then install it and run `helm test`.

- **Predict:** you set `autoscaling.enabled=true`. Why must the template then *omit* `replicas`?

<a id="lab-62"></a>

## Lab 6.2: upgrade, test, roll back (1.5 h) ★ gate

Upgrade a running release to 1.1.0 with all values in a file, preview the change first, run `helm test`, then ship a release whose pods never become ready, and let Helm 4 roll it back by itself within 60 seconds. `helm history` tells the story.

<a id="lab-63"></a>

## Lab 6.3: Kustomize overlays (1.5 h) ★

One base, two overlays. Dev has 1 replica, no fake latency and its own hostname. Prod has 3 replicas, image 1.1.0, a 512 Mi memory limit, a PDB and the real hostname. The base must stay environment-neutral.

<a id="lab-64"></a>

## Lab 6.4: kapp (0.5 h, optional)

Deploy version 1 (with a legacy ConfigMap), then version 2 without it, and watch kapp delete it.

<a id="lab-65"></a>

## Lab 6.5: GitOps with Argo CD from an OCI chart (2 h, optional)

The setup pushes the chart to `oci://localhost:5001/charts` and installs Argo CD. You write the Application's sync policy. The checker scales your Deployment to 0 behind Argo CD's back, and expects it to be put back.

## Retrieval check

1. What is the difference between `helm template` and `helm install --dry-run=server`?
2. Name two Helm 4 changes that affect command lines you may find in old tutorials.
3. When would you choose Kustomize over Helm, and when the other way round?
4. Why does a Kustomize-generated ConfigMap name end in a hash?
5. What does kapp do that `kubectl apply -f dir/` does not?
6. With GitOps, how does a change reach production, and what happens to a `kubectl edit` in production?

<details><summary>Answers</summary>

1. `template` renders locally with no cluster. `--dry-run=server` also sends the objects to the API server for validation and admission, without persisting them.
2. `--atomic` → `--rollback-on-failure`; `--wait` takes a strategy (watcher, legacy or hookOnly); server-side apply is the default.
3. Kustomize for your own apps when plain YAML plus small patches is enough. Helm to *distribute* a configurable package, or when you need logic and a release history with rollback.
4. The hash changes when the content changes, so the Deployment's reference changes and pods roll out with the new config.
5. It tracks the set as one application: it shows a diff, waits for readiness and deletes objects removed from the files.
6. Through a commit (or a pushed chart version) that the controller syncs. A manual edit is reported as drift and, with selfHeal, reverted.

</details>

**Further reading:** [Helm chart best practices](https://helm.sh/docs/chart_best_practices/) · [Helm 4 overview](https://helm.sh/docs/overview/) · [Kustomize](https://kubectl.docs.kubernetes.io/references/kustomize/) · [Argo CD automated sync](https://argo-cd.readthedocs.io/en/stable/user-guide/auto_sync/)
