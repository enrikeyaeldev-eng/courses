# Course design — Platform Engineering for AI Workloads

Course 2 of 3 in the AI-gateway series. Course 1 builds the gateway, this course ships and operates it, and Course 3 attacks and secures it.

Design date: 2026-12-01. Evidence: [`research/report.md`](research/report.md). Principle numbers in brackets, such as **[P3]**, point to section 5 of that report.

---

## 1. Who this is for and what "done" looks like

The learner is an experienced C#/JS developer who has never shipped containers, Kubernetes, CI pipelines or Terraform. They study alone after work.

**Their stated goal: learn as fast as possible without forgetting.** That goal drives four design rules:

1. **The minimum path is the default route.** Everything else is labelled optional and kept off it.
2. **Waste is cut, practice is not.** Prose is short, the diagnostic lets the learner test out of what they know, and labs start from a worked example instead of a blank page. Retrieval practice is never cut. It is the cheapest retention per minute there is (testing effect g ≈ 0.5).
3. **Retention is paid in small daily installments.** Each session opens with ~10 minutes: FSRS flashcard reviews plus a 3-question warm-up from earlier modules. Spacing research says many short spaced reviews beat a long review at the end.
4. **Spaced reviews continue after the course** at a low cost. The Anki deck keeps scheduling reviews (a few minutes a day, dropping fast as intervals grow), so finishing in 4–5 weeks does not mean forgetting by week 10.

The **fast pace is the primary schedule**. A day-by-day plan is in [`content/en/00-start-here.md`](content/en/00-start-here.md#fast-schedule).

The course is planned for two paces:

| Pace | Sessions | Minimum path (63 h) | Full course (~78 h incl. optional, AWS excluded) |
|---|---|---|---|
| **Fast** (12–18 h/week, 2–3 h sessions most weekdays) | 5–7 / week | **3.5–5.5 weeks** | 4.5–6.5 weeks |
| **Steady** (5–8 h/week, two or three 2–3 h sessions) | 2–3 / week | 8–13 weeks | 10–16 weeks |

"Done" means: the gateway is built and scanned by a GitLab CI pipeline, pushed to a registry, and deployed to Kubernetes with a Helm chart. That deployment is declared in Terraform, and the running service is observable through traces, metrics and a token-cost alert. All of it is verified by `course check capstone`.

---

## 2. Learning objectives

Each objective is measurable and checked by a script, not by multiple choice. The "Check" column names the automated checker (`labs/<id>/check.sh`).

| # | Objective — the learner can… | Module | Lab / check |
|---|---|---|---|
| O1 | Write a Dockerfile that builds and runs an ASP.NET Core service on port 8080 | M1 | 1.1 |
| O2 | Produce a multi-stage, non-root, chiseled image under 150 MB with no CRITICAL CVEs and a clean hadolint report | M1 | 1.2 |
| O3 | Tag, push and pull images by tag and by digest, and explain why digests are immutable | M1 | 1.3 |
| O4 | Diagnose a container that builds but will not start, using logs, inspect and exit codes | M1 | 1.4 (break-fix) |
| O5 | Describe a multi-service local stack in Compose with health-gated startup, volumes and config | M2 | 2.1 |
| O6 | Diagnose service-discovery and startup-order failures in Compose | M2 | 2.2 (break-fix) |
| O7 | Create a local cluster and deploy a service with a Deployment and a Service from a private registry | M3 | 3.1 |
| O8 | Diagnose ImagePullBackOff, CrashLoopBackOff and selector/endpoint mismatches with `kubectl` | M3 | 3.2 (break-fix) |
| O9 | Inject non-secret config from ConfigMaps and secrets from Secrets, and explain why Secrets are not encryption | M3 | 3.3 |
| O10 | Configure startup, readiness and liveness probes plus graceful shutdown for a slow-starting service | M4 | 4.1 |
| O11 | Set requests/limits and a HorizontalPodAutoscaler, and explain how requests drive scheduling and HPA | M4 | 4.2 |
| O12 | Run a stateful dependency (vector DB) with a StatefulSet and a PersistentVolumeClaim that survives pod deletion | M4 | 4.3 |
| O13 | Expose a service through Gateway API (Gateway + HTTPRoute) | M4 | 4.4 |
| O14 | Keep long-running and streaming (SSE) AI requests working through the edge and during rollouts | M5 | 5.1 |
| O15 | Schedule an accelerator workload with extended resources, node selectors, taints and tolerations, and explain DRA at concept level | M5 | 5.2 |
| O16 | *(optional)* Serve a real local model in-cluster with a cached model volume | M5 | 5.3 |
| O17 | Package the service as a Helm chart with sensible values, lint it and validate the rendered output | M6 | 6.1 |
| O18 | Upgrade, test and roll back a Helm release | M6 | 6.2 |
| O19 | Express per-environment differences with Kustomize overlays | M6 | 6.3 |
| O20 | *(optional)* Deploy with kapp and with GitOps (Argo CD from an OCI chart) | M6 | 6.4, 6.5 |
| O21 | Write a GitLab CI pipeline with stages, `rules`, `needs`, artifacts and test reports, and run it locally | M7 | 7.1 |
| O22 | Build, scan and gate a container image in CI, with dependency caching | M7 | 7.2 |
| O23 | Extract reusable CI templates with `spec:inputs` | M7 | 7.3 |
| O24 | Deploy from CI into named environments with a manual production gate | M7 | 7.4 |
| O25 | *(optional)* Run the same pipeline on GitLab.com with a self-registered runner | M7 | 7.5 |
| O26 | Declare Kubernetes resources with Terraform providers, and read plan output and state | M8 | 8.1 |
| O27 | Write a reusable Terraform module with validated inputs and outputs, used by two environments | M8 | 8.2 |
| O28 | Store state in a locking remote backend and keep environments separate | M8 | 8.3 |
| O29 | Gate IaC with fmt, validate, tflint, trivy and `terraform test` (mock providers) | M8 | 8.4 |
| O30 | *(optional)* Detect and reconcile drift | M8 | 8.5 |
| O31 | *(optional, paid)* Provision VPC, EKS and ECR on AWS with least-privilege IAM, deploy, then prove a full teardown | M9 | 9.1–9.3 |
| O32 | Export traces and metrics (OpenTelemetry) from the service to a local LGTM stack, and find a request's trace | M10 | 10.1 |
| O33 | Write PromQL for golden signals and token cost, and a unit-tested alert rule for cost burn | M10 | 10.2 |
| O34 | Configure zero-downtime rolling updates with a PodDisruptionBudget, and roll back a bad release | M10 | 10.3 |
| O35 | Restore service under multiple interleaved faults, and write a blameless incident summary | M10 | 10.4 (game day) |
| O36 | Build a golden path (template chart + CI + Terraform module) and onboard a second service with it | M11 | 11.1 |
| O37 | Check AI-generated (or any) manifests against platform guardrails, and fix the violations | M11 | 11.2 |
| O38 | Assemble the end-to-end system: pipeline → registry → Terraform/Helm → observable service | Capstone | capstone |

---

## 3. Diagnostic (skip what you already know)

A self-rating says little about what someone can actually do, so the diagnostic is **performance-based** **[P9]**. It is described in [`content/en/00-start-here.md`](content/en/00-start-here.md#diagnostic), and the module page lists what each test covers.

1. **Five-minute self-screen.** Three "could you do this right now, without looking anything up?" questions per module.
2. **Prove it, then skip.** If you answer yes to all three for a module, run that module's **gate lab** straight away. That lab is the hardest in the module, with no reading, and you get a 45-minute timebox. If `course check <lab>` passes, mark the module skipped with `course skip <module>`. You still do the module's flashcards, because skipping the practice must not mean skipping the retention **[P3]**.

| Module | Gate lab (pass it cold to skip the module) |
|---|---|
| M1 Containers | 1.2 (hardened multi-stage image) |
| M2 Compose | 2.1 |
| M3 K8s fundamentals | 3.2 (break-fix trio) |
| M4 Reliability | 4.1 + 4.4 |
| M5 AI workloads | 5.1 |
| M6 Packaging | 6.1 + 6.2 |
| M7 GitLab CI | 7.2 + 7.3 |
| M8 Terraform | 8.2 + 8.4 |
| M10 Operate | 10.2 |
| M11 Platform | 11.1 |

`course skip` refuses to mark a module skipped unless the gate lab's checker has passed.

---

## 4. Module map

★ = on the **minimum path**. Each lab is one session-sized chunk (1–3 h) that ends at a passing `course check`. Times are **human** estimates for this learner, including reading, retrieval questions and debugging.

```mermaid
flowchart LR
  M0[M0 Start] --> M1[M1 Containers] --> M2[M2 Compose] --> M3[M3 K8s basics] --> M4[M4 Reliability]
  M4 --> M5[M5 AI workloads]
  M4 --> M6[M6 Helm/Kustomize]
  M1 --> M7[M7 GitLab CI]
  M6 --> M7
  M3 --> M8[M8 Terraform]
  M6 --> M8
  M8 -.optional.-> M9[M9 AWS - paid]
  M6 --> M10[M10 Operate]
  M7 --> M11[M11 Platform]
  M8 --> M11
  M10 --> CAP[Capstone]
  M11 --> CAP
  M5 --> CAP
```

| Module | Labs (★ = minimum path) | Min-path hours | Optional hours |
|---|---|---|---|
| **M0 Start here** | ★0.1 setup, diagnostic, study plan | 1.0 | |
| **M1 Containers** | ★1.1 first image (1.5) · ★1.2 slim & harden (2) · ★1.3 registries & digests (1) · ★1.4 break-fix (0.5) | 5.0 | |
| **M2 Compose** | ★2.1 local AI stack (2) · ★2.2 break-fix (1) | 3.0 | |
| **M3 Kubernetes fundamentals** | ★3.1 cluster & first deployment (2.5) · ★3.2 break-fix trio (2) · ★3.3 config & secrets (2) | 6.5 | |
| **M4 Reliability** | ★4.1 probes & graceful shutdown (2) · ★4.2 resources & HPA (2) · ★4.3 stateful vector DB (1.5) · ★4.4 Gateway API (1.5) | 7.0 | |
| **M5 AI workloads** | ★5.1 streaming & long requests (2) · ★5.2 accelerator scheduling (1.5) · 5.3 real local model (2) | 3.5 | 2.0 |
| **M6 Packaging & delivery** | ★6.1 Helm chart (3) · ★6.2 upgrade/test/rollback (1.5) · ★6.3 Kustomize overlays (1.5) · 6.4 kapp (0.5) · 6.5 GitOps/Argo CD (2) | 6.0 | 2.5 |
| **M7 GitLab CI** | ★7.1 pipeline anatomy (2) · ★7.2 build, scan, gate (2.5) · ★7.3 reusable templates (1.5) · ★7.4 environments & deploy (2) · 7.5 GitLab.com (1) | 8.0 | 1.0 |
| **M8 Terraform** | ★8.1 first config (2) · ★8.2 modules (2) · ★8.3 state & envs (1.5) · ★8.4 quality gates & tests (2) · 8.5 drift (1) | 7.5 | 1.0 |
| **M9 AWS (paid, optional)** | 9.1 account guardrails (1, free) · 9.2 VPC/EKS/ECR (3, ~US$1–2) · 9.3 deploy + secrets (2.5) · 9.4 teardown proof (1) | — | 7.5 |
| **M10 Operating it** | ★10.1 telemetry (2) · ★10.2 golden signals, cost alert (2) · ★10.3 safe rollouts (1.5) · ★10.4 game day (2) | 7.5 | |
| **M11 Platform engineering** | ★11.1 golden path (2) · ★11.2 guardrails for AI-generated config (1) | 3.0 | |
| **Capstone** | ★ end-to-end (5) | 5.0 | |
| **Total** | | **63.0 h** | **14.0 h** (+ M9's 7.5 h paid) |

Spaced review costs about 10 minutes per session. It is already counted in the lab times above.

---

## 5. Format choices and why

| Format | Used for | Evidence **[report §]** | Rejected alternative |
|---|---|---|---|
| **One evolving project** (the AI gateway) across all modules | Everything | Project-based learning d ≈ 0.71; doer effect; transfer to a job-like context **[§1.1]** | Isolated toy examples per topic (the KodeKloud/Killercoda pattern): no continuity, weaker transfer |
| **Hands-on labs with automated checkers** that explain failures | Every objective | Doer effect (~6× per activity vs. reading); feedback d = 0.48, information-rich best **[§1.1]** | Multiple-choice-only assessment |
| **Worked example → faded TODOs → independent** within each module | New mechanics | Worked-example effect + expertise reversal → fading **[§1.1]** | Full walkthroughs everywhere (bores an experienced dev) or blank-page tasks (overloads a novice) |
| **Break-fix scenarios** with 3 levels of hints | 1.4, 2.2, 3.2, 8.5, 10.4 | Productive failure g = 0.37–0.58 *after* a basic model exists; debugging is a separate, teachable skill **[§1.1, §2]** | Break-fix as the very first exposure (Kirschner et al.: minimal guidance hurts novices) |
| **Interleaved game day** (faults across layers) | 10.4 | Interleaving g = 0.42, best for confusable categories ("which layer broke?") **[§1.1]** | Blocked practice only |
| **Retrieval questions** at the end of each module, **warm-ups** from earlier modules at the start | All modules | Testing effect g ≈ 0.5; spacing **[§1.1]** | Summaries to re-read (low utility) |
| **Flashcards** (JSON source → Anki TSV export; FSRS recommended) | Commands, concepts, failure signatures | Spaced retrieval; FSRS needs fewer reviews **[§1.1]** | Custom SRS app (more to maintain, no better outcomes) |
| **Mermaid diagrams** next to the text | Architecture, request flow, CI flow | Multimedia principle (words + pictures) **[§1.2]** | "Pick your learning style" paths (myth) |
| **Prediction / self-explanation prompts** inside labs ("predict, then run") | Labs | Self-explanation g = 0.55 **[§1.1]** | — |
| **Implementation-intention study plan** in M0 | Motivation | d = 0.65; self-paced drop-off **[§1.3]** | Nothing (the default MOOC experience) |
| **No custom video**; optional links only | — | Video mainly helps as a *supplement* (g = 0.80 added vs 0.28 replacing) **[§1.1]** | Video-first course |
| **Static reading site** (`npm run build`), phone-friendly, quizzes and flashcards as structured JSON | Reading and review on the phone | Lets spacing happen in spare minutes; structured data can later feed audio review | PDF / slides |

---

## 6. Assessment

- **Every lab** has `labs/<id>/starter/`, `labs/<id>/solution/` and `labs/<id>/check.sh`. Most also have `setup.sh` / `apply.sh` / `cleanup.sh`.
  - `course start <id>` copies the starter into `workspace/<id>/`.
  - `course check <id>` checks the workspace and/or the live system and prints *why* each assertion failed.
- **Checks measure the objective, not the file text.** Where possible they observe behaviour: the container answers on 8080 as a non-root UID; data survives pod deletion; a 45-second stream completes through the Gateway; a rollout causes zero failed requests; an alert rule *fires* in a `promtool` unit test. They don't grep for keywords.
- **Validity is tested.** `course selftest [id|all]` runs, for every lab: setup → starter → **check must FAIL** → solution → **check must PASS** → cleanup. The results are recorded in `evaluation/self-check.md`.
- **Mock mode** keeps AI results deterministic. The gateway's `mock` provider returns fixed text and token counts with configurable latency. The real-model lab (5.3) is optional and its check is tolerant of the model's wording.
- **Retrieval questions and flashcards are not graded.** They are practice, not assessment.

---

## 7. Cost plan

| Item | Cost | Notes |
|---|---|---|
| Everything in M0–M8, M10, M11, capstone | **US$0** | Runs on Docker + kind on the learner's machine. Needs ~8 GB free RAM (16 GB machine recommended), ~25 GB disk. |
| Docker Desktop | US$0 for personal use / small companies | Docker Engine (Linux/WSL2) is always free. Rancher Desktop and Podman Desktop are free alternatives. |
| GitLab.com (lab 7.5, optional) | US$0 | Free tier: 400 compute minutes/month. Using GitLab-hosted runners needs card *verification* (no charge). The lab uses a self-registered runner on the learner's machine instead, which needs no card. |
| Ollama model (lab 5.3, optional) | US$0 | ~400 MB download, ~1.5 GB RAM. |
| **AWS (M9, optional)** | **≈ US$0.30–0.35 per hour while up** | EKS control plane $0.10/h + 2 × t3.small nodes + public IPv4 addresses + ECR storage. No NAT gateway (nodes in public subnets with tight security groups; trade-off explained). A 3-hour session ≈ **US$1–2**. **Forgotten for a month ≈ US$230–250.** Every M9 page opens with this table. |
| AWS guardrails | US$0 | 9.1 creates an AWS Budget with email alerts at US$5 and US$10 before anything else. |

**Teardown.**

- `course aws teardown` runs `terraform destroy`, then `course aws leftovers`. The leftovers check queries the Resource Groups Tagging API for the `course=platform-eng` tag. It also checks the resource types that commonly survive a destroy — load balancers, EBS volumes, ENIs, Elastic IPs, NAT gateways, CloudWatch log groups and ECR repos — and exits non-zero if anything remains.
- Lab 9.4's check *is* that leftovers command.
- Local cleanup: `course cluster down`, `docker compose down -v`.

---

## 8. Repository layout

```
course-2-platform/
  README.md            clone → first lab in < 15 min
  CAPSTONE.md          gateway contract shared with Courses 1 and 3; how to swap in your own
  design.md            this file
  research/report.md   evidence
  content/             reading material (the site is built from here only, never from labs/)
    data/flashcards.json, data/quizzes.json
  labs/<id>/           starter/, solution/, check.sh, (setup|apply|cleanup).sh
  gateway/             ready-made minimal AI gateway (.NET 10) + tests
  platform/            shared assets: kind config, addon manifests, observability stack, policies
  bin/course           CLI: doctor, start, check, hint, solution, selftest, cluster, skip, progress
  site/                static site build (Node), deployable to Vercel
  evaluation/self-check.md
```

---

## 9. Decisions

Judgment calls, with the reasoning for each.

1. **Pace: plan for both 5–8 h/week and 12–18 h/week.** The brief says "5–8 h unless research suggests otherwise". The independent evaluator will assume 12–18 h. Spacing research favours several shorter sessions over one long one, so I give session-sized labs and two schedules rather than picking one.
2. **Minimum path = 63 h; optional = 14 h + paid AWS.** AWS, real-model serving, kapp, Argo CD, GitLab.com and drift are optional. They're either not needed for the capstone or cost money. Kustomize stays on the minimum path because the learner's organisation uses it and it takes 1.5 h.
3. **Windows learners use WSL2.** Every lab script is bash. Docker Desktop on Windows runs on WSL2 anyway, and all the CLI tools are first-class on Linux. Maintaining PowerShell twins of 40 checkers would double the surface for bugs. The README gives exact winget commands to set up WSL2 + Docker Desktop, and from there the Linux commands apply.
4. **kind over k3d/minikube.** kind is the Kubernetes project's own tool, the default in CI, and runs the upstream kubelet, so behaviour matches EKS more closely than k3s does. One node by default to fit 16 GB laptops.
5. **Gateway API (Traefik as the local implementation), not Ingress.** ingress-nginx was retired in March 2026. Gateway API is the recommended successor. Traefik's Helm chart gives a simple NodePort setup on kind. On EKS the same `HTTPRoute`s work with the AWS Load Balancer Controller's Gateway API support; this is explained, not run.
6. **Helm 4.** Helm 3 gets security fixes only until 2027-02-10. Every lab command works in both, and differences (server-side apply) are noted.
7. **Terraform by default, OpenTofu parity.** See report §3. Set `TF=tofu` to run everything with OpenTofu. The selftest runs with both.
8. **Kubernetes backend for remote state locally.** It is a real locking backend (state in a Secret, a Lease for the lock). It teaches the remote-state concepts for free, and the S3 backend (with native S3 locking) is introduced in M9.
9. **BuildKit via the docker CLI in CI, not kaniko.** kaniko was archived by Google in June 2025. On GitLab.com the pipeline uses a `docker:dind` service. Locally, `gitlab-ci-local` mounts the host Docker socket. Both are documented, and Buildah is mentioned as the daemonless alternative.
10. **gitlab-ci-local as the default CI runner.** It is free, needs no account, and runs real job images. Its documented gaps (no `include:component` from a remote catalog; some predefined variables are simulated) are covered by teaching components with `include:local` + `spec:inputs`, which is the same `spec:inputs` mechanism a catalog component uses. Lab 7.5 shows the real GitLab.com run.
11. **OpenAI-compatible endpoint shape** (`POST /v1/chat/completions`) for the gateway. It is the de-facto interface AI gateways expose. That makes the Course 1 swap and the Course 3 attack tooling straightforward.
12. **grafana/otel-lgtm for observability.** One container (Collector + Prometheus + Tempo + Loki + Grafana) instead of kube-prometheus-stack + Tempo + Loki charts. That saves several GB of RAM on a laptop. Production stacks are explained in the reading.
13. **GPU lab with a fake extended resource.** Learners have no GPU. Advertising `example.com/gpu` on the node through the API exercises exactly the same scheduler paths (requests, nodeSelector, taints/tolerations, Pending reasons) that `nvidia.com/gpu` uses. DRA is taught at concept level because it needs a DRA driver.
14. **No Bitnami images or charts anywhere** (catalog moved in 2025). Qdrant uses its official image.
15. **Mock provider is the default model.** It is deterministic, free, has no download and keeps checks repeatable. Ollama is an optional profile and lab.
16. **Course placed in `course-2-platform/`** inside the `courses` repo. The repo name suggests it will hold all three courses, and a subfolder avoids collisions.
17. **Flashcards as JSON, exported to Anki TSV.** One source of truth that works in Anki (FSRS), on the website, and later as audio.
18. **The test environment has an oddity, and the fix is opt-in.** The machine used for the self-check has cgroup v1 and no `CAP_SYS_RESOURCE`. `course cluster up` therefore supports `COURSE_KIND_NODE_IMAGE`/`COURSE_KIND_CGROUPV1=1` overrides. Learners never need them; see `evaluation/self-check.md`.
19. **The learner's goal is "as fast as possible without forgetting"** (added mid-build). In response:
    - The fast pace (12–18 h/week) is the primary schedule.
    - The minimum path is the default route.
    - Reading per lab is capped at ~10 minutes.
    - Every session starts with a mandatory 10-minute spaced review.
    - Retrieval questions are kept. Optional labs and re-reading material were cut instead.

    I did *not* compress the labs themselves. The doer effect and the testing effect are where the learning happens, so removing them would make the course faster but leakier.
20. **Working with AI coding agents is covered in M11** (lab 11.2). Generated config is treated as untrusted input to be checked by guardrails (schema validation + policy). This reflects "shifting down" and the DORA finding that platforms amplify AI's effect.
21. **English/Spanish everywhere, switchable at any time.** Every lesson exists in `content/en/` and `content/es/` with identical lab anchors, every lab has `hints.md` and `hints.es.md`, and flashcards and quizzes hold both languages per item. `course lang es|en` switches hints, flashcards and the page links the CLI prints. Commands, file names and tool output stay in English on purpose: that is what the learner will meet at work. The reading site is built by another agent for all three courses, from these structured files (decided by the learner on 2026-12-01).
22. **Spaced review is built into the CLI.** `course review` uses Leitner boxes (1, 3, 7, 16, 35 days), and only includes modules the learner has reached. `course cards anki` exports the same deck for Anki's FSRS scheduler. This needs no account and no extra tool, and it keeps review at the start of every session (see the learner's goal, Decision 19).
23. **Guardrails use ValidatingAdmissionPolicy (CEL), not Kyverno or Gatekeeper.** It is built into Kubernetes (GA since 1.30), so there is nothing to install and it applies to every path to the cluster. Kyverno and Gatekeeper are named in the lesson as richer alternatives.
24. **The gateway gained an `X-Mock-Fail` header.** Error-rate queries, alerts and the telemetry lab need real failed requests. A header keeps that deterministic and per-request, without a chaos sidecar.
25. **The capstone checks `gateway_tokens_total`.** Both this course's gateway and the Course 1 gateway emit `gateway.tokens`, so the same checker passes for either one (Course 1 has no `gateway.llm.requests` counter). The probe paths and chat route differences are handled by chart values (`probes.*.path`, `tests.chatPath`) and by the checkers' `/v1/chat` fallback.
26. **The Course 1 swap kit lives in `platform/course1/`.** Course 1 ships no Dockerfile, so this course provides one (chiseled `-extra`, because Course 1 needs ICU) plus Helm values. It was built and started in the sandbox: `/health/live` returned Healthy, and `/health/ready` returned Degraded because no API client was configured.
27. **Lab numbering for the capstone is `12.1`**, so the CLI treats it like any other lab (`course start 12.1`).

---

## Appendix A — how a module page is laid out

1. **Warm-up** (5 min): 3 retrieval questions from *earlier* modules.
2. **Why this matters** (1 paragraph, with an AI-gateway example).
3. **Concepts**: short, with a diagram, jargon defined on first use.
4. **Labs**: a worked example first, then TODOs, prediction prompts, `course check`, and hints in three levels.
5. **Retrieval check**: 5–8 questions, answer *before* expanding.
6. **Flashcards** added to the deck for this module.

## Appendix B — GitHub Actions mapping

This lives in `content/en/07-gitlab-ci.md` (and `content/es/`).

## Appendix C — CKAD domain coverage

| CKAD domain (weight) | Modules |
|---|---|
| Application Design and Build (20 %) | M1, M3, M4.3 |
| Application Deployment (20 %) | M3, M6, M10.3 |
| Application Observability and Maintenance (15 %) | M3.2, M4.1, M10 |
| Application Environment, Configuration and Security (25 %) | M3.3, M4.2, M5.2, M11.2 |
| Services and Networking (20 %) | M3.1, M4.4, M5.1 |

Not covered and needed for CKAD: NetworkPolicy depth, Jobs/CronJobs, ServiceAccounts/RBAC detail, and exam speed. Use killer.sh (2 sessions are included with the exam).
