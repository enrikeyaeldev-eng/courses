---
title: "8 · Terraform"
module: M8
minutes: 510
---

# 8 · Infrastructure as code with Terraform (or OpenTofu)

**English** · [Español](../es/08-terraform.md)

## Warm-up

1. What does a Helm release's revision history let you do?
2. How do you keep a secret value out of a GitLab pipeline file?
3. Kustomize overlays vs Helm values: which one uses templates?

<details><summary>Answers</summary>

1. Roll back to an earlier revision, and see what changed when.
2. Store it as a masked/protected CI/CD variable (type File if it is a file) and reference the variable.
3. Helm. Kustomize patches plain YAML.

</details>

## Why this matters

The cluster, its namespaces, its secrets, the cloud network and the managed database must be as reproducible as the app. **Terraform** describes infrastructure in code, shows a **plan** of what will change before it changes anything, and records what it manages in a **state** file. The same workflow drives Kubernetes objects locally (free) and AWS in Module 9.

**Terraform or OpenTofu?** Terraform (HashiCorp/IBM, Business Source License) is still what most job ads name. OpenTofu is its open-source fork (Linux Foundation / CNCF), with the same language and providers. This course uses `terraform` by default; set `TF=tofu` and every lab and checker uses OpenTofu instead. Everything you learn transfers.

## Concepts

- **Provider**: a plugin that talks to an API (kubernetes, helm, aws). **Resource**: something Terraform creates and owns. **Data source**: something it only reads.
- **The core loop**: `init` (download providers and modules, configure the backend) → `plan` (diff code vs state vs reality) → `apply` → `destroy`. *Read every plan.* `-/+` means destroy and re-create.
- **References** (`kubernetes_namespace_v1.lab.metadata[0].name`) create **implicit dependencies**: Terraform builds a graph and orders operations by it.
- **Variables** (with `type`, `description`, `validation`), **outputs**, and **modules**, which are folders of `.tf` files called with inputs. A good module fails at plan time with a clear message.
- **State**: Terraform's record of what it manages. It can contain secrets, so never commit it. A **remote backend** stores it centrally and **locks** it during operations, so two people cannot apply at once. Locally the course uses the `kubernetes` backend (a Secret, plus a Lease as the lock); on AWS, S3 with native locking.
- **One state per environment** (separate folders or backends), so a mistake in dev can never destroy prod.
- **Quality gates**: `fmt -check`, `validate`, **tflint** (linting), **trivy config** (misconfigurations), and `terraform test` with **mock providers**: unit tests that need no cloud and cost nothing.
- **Drift**: reality changed outside Terraform. `plan -refresh-only` shows it. You decide: accept it (change the code) or revert it (apply).

```mermaid
flowchart LR
  code[.tf code] --> plan{{terraform plan}}
  state[(state\nkubernetes backend)] --> plan
  real[(real API\ncluster / AWS)] --> plan
  plan -->|you read it| apply{{apply}} --> real
  apply --> state
```

<a id="lab-81"></a>

## Lab 8.1: your first configuration (2 h) ★

Declare the gateway's Deployment and Service (the namespace and ConfigMap are given) with the kubernetes provider, plus an output built from attributes. Then `init`, `plan`, `apply`, `state list`, and a plan that says *No changes*.

- **Predict:** you change `replicas` from 2 to 3 in the code. What symbol does the plan show for the Deployment, `~` or `-/+`?

<a id="lab-82"></a>

## Lab 8.2: a module and two environments (2 h) ★ gate

Write `modules/ai-gateway` (a Helm release via the helm provider) with validated inputs, so that `image_tag = "latest"` or `replicas = 0` fails at plan time. Use it from `envs/dev` and `envs/prod`.

<a id="lab-83"></a>

## Lab 8.3: remote state and locking (1.5 h) ★

Apply both environments with local state, then move each one into the kubernetes backend with `terraform init -migrate-state`. Watch the lock appear (`kubectl -n tf-state get leases`) while an apply waits for your "yes".

<a id="lab-84"></a>

## Lab 8.4: quality gates and tests (2 h) ★ gate

Make the module pass `fmt`, `validate`, tflint with preset `all`, and trivy; write `tests/*.tftest.hcl` with a mock helm provider; and write the `gate.sh` you would run in CI. The checker *mutates* your module to make sure your tests can actually fail.

<a id="lab-85"></a>

## Lab 8.5: drift (1 h, optional)

Overnight, someone scaled the gateway and removed a mandatory label by hand. Find both changes, accept one, revert the other, and write a short drift report.

## Retrieval check

1. What three things does `plan` compare?
2. Why must state never be committed to Git, and what replaces local state in a team?
3. What makes a variable validation fail at *plan* time instead of in the cluster?
4. What is a mock provider for, and what can it *not* tell you?
5. How do you keep dev and prod from sharing state?
6. Drift found: when do you change the code, and when do you apply?
7. What does `-/+` mean in a plan, and why should it make you stop?

<details><summary>Answers</summary>

1. Your code, the state, and the real infrastructure (refreshed from the API).
2. It can contain secrets and goes stale; a remote backend with locking (S3, the kubernetes backend, HCP Terraform…).
3. `validation { condition … }` blocks on the variable, evaluated when the module is planned.
4. It fakes the provider so tests run without credentials or cost. It cannot tell you whether the real API accepts the values.
5. Separate root folders (or workspaces) with separate backends/keys, here different `secret_suffix` values.
6. Change the code when the manual change was right (accept it). Apply when it was wrong (revert it).
7. Destroy and re-create the resource. That can mean downtime or data loss, so find out which attribute forces replacement.

</details>

**Further reading:** [Terraform language](https://developer.hashicorp.com/terraform/language) · [terraform test and mocks](https://developer.hashicorp.com/terraform/language/tests/mocking) · [OpenTofu](https://opentofu.org/docs/)
