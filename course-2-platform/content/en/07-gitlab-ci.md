---
title: "7 · GitLab CI"
module: M7
minutes: 540
---

# 7 · GitLab CI: from commit to deployed, automatically

**English** · [Español](../es/07-gitlab-ci.md)

## Warm-up

1. Why should a Dockerfile copy `*.csproj` and restore before copying the source?
2. Which Helm 4 flag makes a failed upgrade roll itself back?
3. What does Trivy's `--exit-code 1` change?

<details><summary>Answers</summary>

1. Layer caching: restore re-runs only when dependencies change.
2. `--rollback-on-failure`.
3. It makes the scan *fail* the command when findings match, which turns a report into a gate.

</details>

## Why this matters

Everything you have done by hand (test, build, scan, push, deploy) must happen the same way on every change, without you. A **pipeline** does that, and it is also the place to enforce the rules: "no image with a fixable CRITICAL CVE reaches production", "production needs a human click". GitLab CI is defined in one file, `.gitlab-ci.yml`, in the repository.

## Concepts

- **Pipeline → stages → jobs.** Jobs in one stage run in parallel; stages run in order. **`needs:`** turns this into a graph (DAG): a job starts as soon as the jobs it needs are done. `needs: []` starts it immediately.
- **`rules:`** decide whether a job (or, with `workflow:rules`, the whole pipeline) runs: on merge requests, on the default branch, on tags… `only/except` is deprecated.
- **Artifacts** pass files to later jobs and to the UI: `reports: junit` shows test results in the merge request, and `reports: dotenv` turns `KEY=value` lines into variables for later jobs (for example, the image digest).
- **Cache** keeps downloaded dependencies between pipelines. `cache:key:files` hashes your project files, so the cache only changes when dependencies change.
- **Templates and `spec:inputs`**: a reusable file with declared inputs (`$[[ inputs.name ]]`) that are typed, have defaults, can be limited to allowed values, and are checked *before* the pipeline starts. This is the modern alternative to copy-pasting jobs, and the basis of GitLab CI/CD components.
- **Environments and deployments**: `environment: production` records each deploy. `when: manual` adds a play button, and `resource_group` stops two pipelines deploying at once.
- **Runners** execute jobs. GitLab.com's free tier gives 400 compute minutes a month on shared runners (identity verification required); you can also register your own runner on your laptop.

**Running it locally.** All labs run with **gitlab-ci-local**: the same `.gitlab-ci.yml`, run in Docker on your machine, in seconds, for free. The course wires it to your Docker engine (to build images) and to the kind network (to deploy). Lab 7.5 runs the real thing on GitLab.com.

```mermaid
flowchart LR
  ut[unit-tests] --> bi[build-image] --> sc[scan-image\nTrivy gate] --> pr[promote / deploy-staging] --> pd[deploy-production\n▶ manual]
  lint[lint-dockerfile\nneeds: []]
```

<a id="lab-71"></a>

## Lab 7.1: pipeline anatomy (2 h) ★

`course start 7.1` turns `workspace/7.1/` into a Git repository with the gateway inside. Write `workflow:rules`, stages, a JUnit report kept even on failure, and a lint job that starts at once. Use `gitlab-ci-local --preview` (the pipeline as GitLab sees it) and `gitlab-ci-local --list` as you go.

<a id="lab-72"></a>

## Lab 7.2: build, scan, gate (2.5 h) ★ gate

Add a NuGet cache keyed on project files, build and push `…:$CI_COMMIT_SHORT_SHA`, hand the digest to later jobs, gate on Trivy, and **promote** exactly the scanned digest to `:main`, only on the default branch.

- **Predict:** promote-image retags by digest rather than rebuilding. What could differ if it rebuilt instead?

<a id="lab-73"></a>

## Lab 7.3: reusable templates with spec:inputs (1.5 h) ★ gate

Turn the copy-pasted build+scan jobs into a template with three inputs (`name` required, `context` with a default, `severity` restricted by `options:`), then include it twice. The checker also proves that an invalid input is rejected before any job runs.

<a id="lab-74"></a>

## Lab 7.4: environments and the production gate (2 h) ★

Staging deploys automatically from the default branch; production needs a click, comes after staging, and is never deployed by two pipelines at once. The kubeconfig arrives as a **file variable** (on GitLab.com: Settings → CI/CD → Variables, type *File*, protected and masked).

<a id="lab-75"></a>

## Lab 7.5: the same pipeline on GitLab.com (1 h, optional)

Push to a private GitLab.com project and adapt two jobs: build with a `docker:dind` service, and push to the project's own registry with `$CI_JOB_TOKEN`. The checker reads your pipeline's status through the API, using a read-only token you export in your shell (never commit it).

## Coming from GitHub Actions?

| GitHub Actions | GitLab CI |
|---|---|
| workflow file in `.github/workflows/` | `.gitlab-ci.yml` (+ `include:`) |
| `on: push / pull_request` | `workflow:rules` with `$CI_PIPELINE_SOURCE`, `$CI_COMMIT_BRANCH` |
| `jobs.<id>.needs` | `needs:` |
| reusable workflows / composite actions | `include:` templates with `spec:inputs`, CI/CD components |
| `actions/cache` | `cache:` with `key:files` |
| `actions/upload-artifact` | `artifacts:` (`reports:junit`, `reports:dotenv`) |
| `environment:` + required reviewers | `environment:` + `when: manual` (+ protected environments) |
| `concurrency:` | `resource_group:` |
| `secrets.X` | CI/CD variables (masked, protected, type File) |

## Retrieval check

1. What does `needs: []` do?
2. Why use `workflow:rules`, and what happens if no rule matches?
3. How does the image digest get from the build job to the promote job?
4. What is the difference between `$[[ inputs.x ]]` and `$X`?
5. Why does promote-image depend on scan-image even though it does not use its output?
6. What does `resource_group: production` prevent?

<details><summary>Answers</summary>

1. The job does not wait for earlier stages; it starts immediately.
2. To create pipelines only where they are useful (merge requests, the default branch, tags), saving minutes. If no rule matches, no pipeline is created.
3. The build job writes `IMAGE_DIGEST=…` into a file published as `artifacts:reports:dotenv`, and jobs that `need` it get the variable.
4. Inputs are replaced when the file is included, before the pipeline exists, and are validated. Variables are expanded at run time.
5. That dependency *is* the gate: if the scan fails, promote never runs.
6. Two pipelines deploying production at the same time; GitLab queues them instead.

</details>

**Further reading:** [GitLab CI YAML reference](https://docs.gitlab.com/ci/yaml/) · [spec:inputs](https://docs.gitlab.com/ci/inputs/) · [gitlab-ci-local](https://github.com/firecow/gitlab-ci-local)
