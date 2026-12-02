---
title: "11 · Platform engineering"
module: M11
minutes: 180
---

# 11 · Platform engineering: golden paths and guardrails

**English** · [Español](../es/11-platform.md)

## Warm-up (one question from each of four modules)

1. Which Kustomize feature makes a config change roll pods automatically?
2. What does `spec:inputs` validate, and when?
3. Where does a Terraform module's `validation` run?
4. Which pod `securityContext` setting makes Kubernetes refuse to run the container as root?

<details><summary>Answers</summary>

1. The content-hash suffix on generated ConfigMaps/Secrets.
2. The inputs' presence, types, regex and options, when the file is included, before any job runs.
3. At plan time, when the module's inputs are evaluated.
4. `runAsNonRoot: true`.

</details>

## Why this matters

You now know Docker, Kubernetes, Helm, GitLab CI, Terraform and observability. Most developers on your future teams will not, and should not have to. **Platform engineering** packages that knowledge into a product other teams use: a **golden path** (the easy, supported way to ship a service) plus **guardrails** (rules that stop dangerous configuration, whoever or whatever wrote it, including an AI assistant).

## Concepts

- **Golden path (paved road)**: opinionated templates (a chart, a CI template, a Terraform module) plus a scaffold, so that a new service is production-shaped by default. It is *optional* and attractive, not mandatory: teams follow it because it is the fastest way.
- **Platform as a product**: the users are developers. Measure time-to-first-deploy, ask for feedback, and treat confusion as a bug in the platform.
- **Guardrails vs gates**: guardrails are automatic, fast and explain themselves ("memory limit required"). Use them where a rule must never be broken. Use human review for judgment calls.
- **ValidatingAdmissionPolicy (VAP)**: Kubernetes' built-in policy engine (GA since 1.30). Rules are written in **CEL** expressions and checked by the API server, so they apply to `kubectl`, Helm, CI and Argo CD alike. Test any manifest with `kubectl apply --dry-run=server`. (Kyverno and OPA Gatekeeper are popular alternatives with more features.)
- **AI-generated configuration**: assistants write plausible YAML fast and repeat common bad habits (`:latest`, privileged containers, secrets in env, public load balancers). Put the rules in the platform, not in a reviewer's memory, so they apply to every author.

```mermaid
flowchart LR
  dev[developer or AI assistant] -->|scaffold.sh| svc[services/hello\nDockerfile + main.tf]
  svc -->|CI template| img[(registry)]
  svc -->|Terraform module → chart| api[API server]
  api -->|ValidatingAdmissionPolicy| ok{allowed?}
  ok -- yes --> run[running service\nPDB, probes, non-root, route]
  ok -- no --> msg[clear error message]
```

<a id="lab-111"></a>

## Lab 11.1: the golden path (2 h) ★ gate

For one hour, you are the "hello" team, who know Docker but nothing else. Using only `platform/golden-path/`, scaffold the service, build and scan it in CI, deploy it with the generated Terraform, and write feedback for the platform team. Count your commands.

<a id="lab-112"></a>

## Lab 11.2: guardrails for AI-generated config (1 h) ★

An assistant produced manifests for "the gateway with its API key, reachable from outside". Run `kubectl apply --dry-run=server -f ai-generated/`, then fix every violation *while keeping the intent* (the app still runs and still gets its key). Then write one more guardrail yourself: no `:latest`, no untagged images.

## Retrieval check

1. What makes a golden path different from a mandatory standard?
2. Why enforce rules in admission control rather than only in CI?
3. What does `kubectl apply --dry-run=server` do that `--dry-run=client` does not?
4. Name four things guardrails commonly reject in AI-generated manifests.
5. Why must the image rule look only at the last path segment for the `:` check?

<details><summary>Answers</summary>

1. It is the easiest supported way, chosen because it saves time; teams *can* leave it (and then own the extra work).
2. Every path to the cluster (kubectl, Helm, Argo CD, other pipelines) goes through the API server; CI checks only cover one path.
3. It sends the objects through the API server, including admission policies, without saving them.
4. Any four of: `:latest` or untagged images, missing resources, missing probes, privileged containers or privilege escalation, running as root, hostPath volumes, literal secrets in env, LoadBalancer/NodePort Services.
5. Because the registry host can contain a port (`localhost:5001/…`), which also has a colon.

</details>

**Further reading:** [CNCF Platforms white paper](https://tag-app-delivery.cncf.io/whitepapers/platforms/) · [ValidatingAdmissionPolicy](https://kubernetes.io/docs/reference/access-authn-authz/validating-admission-policy/) · [CEL in Kubernetes](https://kubernetes.io/docs/reference/using-api/cel/)
