---
title: "12 · Capstone"
module: Capstone
minutes: 300
---

# 12 · Capstone: one commit to an observable, production-shaped gateway

**English** · [Español](../es/12-capstone.md)

## Warm-up (from the whole course)

1. What turns a scan into a gate?
2. How does a later job learn the digest that an earlier job built?
3. Which Terraform backend keeps state in the cluster, and what does it use as the lock?
4. Which label makes a namespace subject to the course guardrails?
5. Which two values tell the gateway where and under which name to send telemetry?

<details><summary>Answers</summary>

1. A non-zero exit on findings (`--exit-code 1`), with later jobs depending on it.
2. Through a `dotenv` report artifact (`IMAGE_DIGEST=…`) and `needs:`.
3. The `kubernetes` backend; a Lease.
4. `course.platform/guardrails=enforced`.
5. `OTEL_EXPORTER_OTLP_ENDPOINT` and `OTEL_SERVICE_NAME` (chart: `otel.endpoint`, `otel.serviceName`).

</details>

## What you build

```mermaid
flowchart LR
  commit((git commit)) --> ut[unit-tests\nJUnit] --> bi[build-image\npush :sha, dotenv digest] --> sc[scan-image\nTrivy gate]
  infra[infra\nterraform apply\nkubernetes backend] --> dep
  sc --> dep[deploy ▶ manual\nhelm --rollback-on-failure\nimage@digest] --> sm[smoke\nhelm test + chat 200]
  dep --> run[(namespace capstone\nquota · secret · guardrails)]
  run -- OTLP --> lgtm[Grafana: traces + metrics]
```

<a id="lab-121"></a>

## Lab 12.1: the capstone (5 h) ★

`course start 12.1` gives you a repository with the gateway, the chart, `REQUIREMENTS.md`, and two local CI variables (`KUBE_CONFIG` as a file and `GATEWAY_API_KEY`). There is much less scaffolding than in the labs: every requirement points to the lab where you did it before. Work one job at a time:

```bash
gitlab-ci-local unit-tests
gitlab-ci-local build-image scan-image
gitlab-ci-local infra
gitlab-ci-local --manual deploy deploy smoke
course check 12.1
```

The checker reads your pipeline, inspects the Terraform state and the namespace, calls the gateway through the edge with and without the key, runs `helm test`, and finds your service's metrics and traces.

## Then: swap in your Course 1 gateway

The series' point is that *your* gateway runs on *your* platform. [CAPSTONE.md](../../CAPSTONE.md) lists the differences: the probe paths, the `/v1/chat` route, the Ollama models and the API client settings. It also gives you the ready-made Dockerfile and Helm values in `platform/course1/`. Run the same pipeline with your gateway and get it green.

## Before you finish the course

- Run `course progress`, and `course review` until no cards are due.
- Write three sentences in your own words: what happens, step by step, between `git push` and a token reaching a user? This is the interview question, and the capstone is your answer.
- Optional next steps: the AWS module (Module 9) to run all of this on EKS, the CKAD exam (this course covers its domains; see `design.md`, Appendix C), and Course 3, which attacks this platform.
