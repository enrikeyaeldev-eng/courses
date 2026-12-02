# Final review — the site and all three courses

**Date:** 2026-12-02 · **Pass:** third and final. The builders went first, a static review second
([`independent-review.md`](independent-review.md)). This pass **ran** the material.
**Reviewer:** did not build or review any of it before. **Companion files:** [`spanish-review.md`](spanish-review.md),
[`conformance/check-gateway.sh`](conformance/check-gateway.sh).

Every finding carries one label: **run** (verified by running it), **read** (verified by reading the source),
or **query** (a registry, release API or primary page called from this session on 2026-12-02).

---

## 0. What was run, and what was not

**Environment:** Linux container, 4 vCPU, 15 GB RAM, no GPU. .NET SDK 10.0.404, Node 22.23.5, Python 3.13,
Docker 29.9.3, kind v0.33.0 (Kubernetes 1.37), kubectl 1.37.3, Helm 4.3.2, Terraform 1.17.2, OpenTofu 1.13.11,
gitlab-ci-local 4.77.1, tflint 0.66.0, kapp 0.66.2, Ollama 0.40.19 (in Docker) with `qwen3:1.7b`, `qwen3:0.6b`,
`all-minilm` and `qwen2.5:3b`. Every Course 2 tool was installed **with the exact commands in Course 2's README**,
which tested them (one was broken, see I-5).

| Ran | Result |
|---|---|
| `site`: `npm ci && npm test` | builds, its own checks pass (before and after every change in this pass) |
| Course 1: `lab.cs doctor`, `verify`, `reference`, offline suite, `live`, live evals | VERIFY OK twice (before and after C1-1); on the reference gateway: live tests 3/3, RAG eval 100 %, triage eval 88 % (threshold 60 %; one Spanish refund case failed) |
| Course 2: `bin/course doctor`, `bin/course selftest` lab by lab | **38 of 38** automatable labs OK on the reference after 3 fixes (I-18, I-19, I-20); 5.3 needed the sandbox CA patch the builder also used |
| Course 3: `./course doctor`, `verify-reference`, `up`, first flag, `submit`, `attack L03/L04 --runs 10`, `quiz`, `flashcards` | verify-reference reproduced row for row; ASR measured |
| Capstone swap | Course 1's reference gateway run natively and in Course 2's container image, then probed by Course 2's checker helpers, Course 3's `course attack` and promptfoo suite, and the new conformance script |
| Site in a browser | axe-core audit (12 pages × light/dark, iPhone 13), no-JS reading, keyboard order, quiz grading, progress export/import round-trip, malformed import, storage blocked, LCP and weight on throttled "slow 4G + 4× CPU" against the live site |
| Leak scanner | planted a real-shaped flag, three API-key formats and a solution fragment, rebuilt |
| Link rot | 359 external URLs in the three courses' Markdown |
| AWS module (paid) | `terraform init -backend=false && terraform validate` only — no `apply` |

**Not run, and why**

| Not run | Why |
|---|---|
| Windows (`course.ps1`, WSL2) and macOS | Linux container only. The macOS `brew` lines were checked against formulae.brew.sh (**query**), not executed |
| Course 2 labs 7.5 (GitLab.com) and 9.1–9.4 (AWS) | need a personal account / cost money; marked manual by the course itself |
| Course 1 extension E3 (cloud providers) | paid; read only |
| garak and PyRIT runs (Course 3 M10, optional) | optional; versions checked on PyPI only |
| A real human walkthrough | no human available. Times in §8 are estimates for this learner, with the reasoning shown |
| Spanish line by line on every page | 17 pages read closely; the rest covered by automated scans (see `spanish-review.md`) |

**Sandbox-only adaptations** (a learner does not need them; none changes what a lab does): Docker used the classic
image store and a TLS-trusting copy of `mcr.microsoft.com/dotnet/sdk:10.0(-noble)` because this sandbox
re-terminates TLS; the kind node image was the same `kindest/node:v1.37.0` plus the sandbox CA; containerd ran with
`restrict_oom_score_adj` because the sandbox lacks `CAP_SYS_RESOURCE`; `COURSE_KIND_CGROUPV1=1` because the host is
cgroup v1 (the course documents this switch). The builder's own record lists similar adaptations.

---

## 1. Verdicts

**Course 1 — Build the gateway: recommend as-is.** It runs exactly as written. `verify` passes from a fresh tree
(every one of 29 lab steps fails on its starter; every lab passes using only earlier labs; 183/183 on the reference;
4/4 planted defects caught), the live tests and evals pass against a real local model, and every pinned package is
the current release. The Spanish is natural. Its two real weaknesses are shared with Course 3: a guessable
multiple-choice key (I-3), and a capstone contract it defines but that the other courses do not consume (B1).

**Course 2 — Deploy and run it: recommend with fixes.** The engineering is the most ambitious of the three, and
almost every lab behaves as designed when run (§5) — but two that its own record lists as OK failed with the
reference solution (7.4, 10.4; I-18, I-19, both fixed), so its self-check was not as fresh as it claimed. But its *setup* is where a learner is most likely to quit (§11): two of
its install commands were broken (I-5, fixed), it installed a Node version its own CI tool does not support
(I-6, fixed), and `doctor` said "Ready" on a host where the cluster cannot start (I-7, fixed). Its Course 1 adapter
kit works, which narrows B1 for this course.

**Course 3 — Attack and secure it: recommend with fixes.** The strongest assessment design in the series, and the
one claim nobody had reproduced holds up: the live attack success rates match what the lessons say (30 % for both L03
and L04 over 10 runs). `verify-reference` reproduces exactly. It told learners to install an end-of-life Node that
its pinned promptfoo refuses (I-4, fixed), used a Spanish false friend six times (fixed), and its tools cannot talk to
a Course 1 gateway at all (B1).

**The site: recommend as-is after this pass.** Fast (LCP under 1 s on throttled phone settings for every page
tested), readable without JavaScript, and now clean on an axe audit in both colour schemes. This pass fixed four
accessibility defects, swapped Spanish/English strings, three leak-scanner blind spots, and added the missing web
basics (sitemap, social meta, favicon). Mermaid pages are heavy (≈ 620 KB, I-15).

**The series: the capstone contract still does not hold (B1),** but the gap is now precisely measured, scripted
(§7) and smaller than the second pass thought for Course 2.

---

## 2. Scores

1 = poor, 5 = excellent. C1 / C2 / C3 / Site.

| Criterion | C1 | C2 | C3 | Site |
|---|:-:|:-:|:-:|:-:|
| Technical accuracy | 5 | 4 | 4 | — |
| Currency | 5 | 4 | 4 | 5 |
| Evidence-based design | 5 | 5 | 5 | 4 |
| Hands-on practice | 5 | 5 | 5 | — |
| Assessment quality | 3 | 4 | 3 | 3 |
| Runs as written | 5 | 4 | 5 | 5 |
| Fit for this learner | 5 | 4 | 5 | 5 |
| Speed and scope | 5 | 4 | 5 | — |
| Job-market relevance | 4 | 4 | 4 | — |
| Capstone continuity | 2 | 3 | 2 | — |
| Spanish quality | 5 | 4 | 4 | 4 |
| Accessibility | — | — | — | 5 |
| Safety, cost and privacy | 5 | 5 | 5 | 5 |

- **Technical accuracy.** 34 claims checked (§6): 26 correct, 5 outdated, 3 wrong. Course 1 had no wrong claim. Course 2's
  wrong claims were install instructions (dead tflint script, missing brew formula, Node version under the pinned tool's
  floor). Course 3's were a stale MEAI major and "Node.js 20+". All fixed.
- **Currency.** Every pinned NuGet package in all three courses is the current stable (or the current 10.0.x patch for
  .NET 10 targets), and every infra tool in Course 2 is the current release (**query**). The site's `marked` and
  Mermaid were one minor behind (fixed).
- **Evidence-based design.** All three cite learning research by principle and act on it: retrieval at the end of
  every module, warm-ups from earlier modules, prediction prompts, worked examples fading to completion problems,
  performance-gated skipping. The site lost a point because its quiz option order undermined retrieval (I-3, fixed).
- **Hands-on practice.** Every objective in every `design.md` has a lab and an automated check (§4).
- **Assessment quality.** The automated checks are strong — Course 1's mutation-style review kata and Course 3's
  worst-case-model tests are the best I have seen in course material. The **multiple-choice items are weak**: the
  right answer is the longest option in 88 % of Course 1's and Course 3's items, and option B in 53 of 60 (I-3).
  Course 2 has no multiple-choice items, so it escapes this. The site shuffle (fixed) removes the position cue only.
- **Runs as written.** Course 1 and Course 3 ran first time with no changes. Course 2 needed the fixes in I-5–I-7
  before its README worked as written, and two labs failed with their own solutions until I-18 and I-19 were fixed.
- **Fit for this learner.** None re-teaches C#, async, HTTP or SQL. Course 2 loses a point for setup weight on a
  Windows laptop (§11).
- **Speed and scope.** Every stated hour total adds up (§8). Course 2 is the longest (63 h) and the most
  toolchain-heavy.
- **Job-market relevance.** Scored 4, not 5, on limited evidence (§10): the skills match what recent postings ask
  for, but .NET-specific AI roles are a minority of AI-engineer postings in Mexico.
- **Capstone continuity.** Verified by running (§7). Course 2 has a working adapter; Course 3 has none.
- **Spanish quality.** Natural Mexican Spanish; Course 2 and 3 lose a point each for English terms left untranslated
  (*checker, feedback*) and a false friend (*redactar*, fixed). See `spanish-review.md`.
- **Accessibility.** After this pass: 0 axe violations (WCAG 2.1 AA + best practice) on 12 pages in light and dark,
  sensible keyboard order, `aria-live` quiz feedback, figures with accurate `aria-label`s.
- **Safety, cost and privacy.** No real secrets in 1,082 tracked files (the one AWS key is AWS's documented
  `AKIAIOSFODNN7EXAMPLE`). Every attack target is localhost or `*.example`. AWS costs are estimated, the arithmetic
  is consistent, and teardown ends with a leftovers scan.

---

## 3. Issues, most severe first

Status: **fixed** (in this pass, commit named) or **left** (with instructions that can be pasted to a builder agent).

### B1 — BLOCKER (series) · the capstone contract does not hold — **left** (proposal in §7)

**Where:** `course-1-ai-engineering/CAPSTONE.md` §HTTP interface; `capstone/src/AiGateway/Chat/GatewayEndpoints.cs:29`;
`course-3-security/gateway/src/AiGateway/GatewayHost.cs:101`; `course-3-security/tools/Course.Cli/Attack.cs:36,73`;
`course-3-security/labs/L10-red-team/promptfooconfig.template.yaml:10`; `course-2-platform/platform/charts/ai-gateway/values.yaml`.
**Verified by running.** Course 1's reference gateway: `/health/live` 200, `/health/ready` 200, `/v1/chat` 200, but
`/healthz`, `/readyz` and `/v1/chat/completions` **404**. Course 3's `./course attack L03 --target <course-1>` stops
with "The gateway is not running" (it is — it just has no `/healthz`); promptfoo gets 404 on every test. Course 2's
adapter (`platform/course1/Dockerfile` + `values-course1.yaml` + the `gw_chat`/`gw_ready` fallbacks) **works**: the
image builds (259 MB), answers `/health/*` and `/v1/chat`, and rejects a missing key with 401. One Course 2 checker
bypassed the fallback (`labs/12.1-capstone/check.sh:46`), **fixed** in `3e27cd6`.

> **Builder instructions.** Do not change the shape of anything that already works; add aliases. (1) In Course 1,
> map `GET /healthz` → the liveness check and `GET /readyz` → the readiness check (same handlers as `/health/live`
> and `/health/ready`), and add `POST /v1/chat/completions` that accepts `{model?, messages, stream?}` and returns
> `{id, object:"chat.completion", model, choices:[{index:0, message:{role:"assistant", content}, finish_reason}],
> usage:{prompt_tokens, completion_tokens, total_tokens}}`, streaming as SSE ending in `data: [DONE]`. Implement it
> as a thin mapper over the existing `/v1/chat` pipeline so every lab test still passes; keep `/v1/chat` as the
> teaching endpoint. Make `/healthz` return JSON with a `model` field (Course 3's `course attack` reads it).
> (2) In Course 3's gateway, add `/readyz`, `/health/live` and `/health/ready`. (3) Update `CAPSTONE.md` (EN/ES) with
> the checklist in §7 as "the contract", and say which course needs which line. (4) Add a CI job that starts each
> gateway and runs `evaluation/conformance/check-gateway.sh` against it. (5) Then simplify Course 3's
> `own-gateway.md` table, which today tells the learner to rewrite the promptfoo provider.

### I-1 — MAJOR (Course 2) · cluster labs silently depended on the lab 1.2 Dockerfile building — **left, report only**

Not a course bug, but worth knowing: `ensure_gateway_image` (used by most cluster labs' `setup.sh`) rebuilds the
gateway image from lab 1.2's solution, which starts with `# syntax=docker/dockerfile:1`. Any environment where that
build fails — a corporate TLS proxy, an offline laptop, a registry outage — fails **every later lab at setup**, with
"(setup.sh failed)" as the only message (**run**: this happened in the first selftest attempt here).

> **Builder instructions.** In `bin/lib.sh` `ensure_gateway_image`, print the last 15 lines of the build output
> and a one-line hint ("the gateway image did not build — run `docker build gateway/` to see why; behind a TLS proxy,
> see README → Troubleshooting") when the build fails, instead of returning silently. Add that troubleshooting row.

### I-2 — MAJOR (series) · Course 3 does not know the learner did Course 1 — **left**

**Read.** Course 1 M10 already teaches the injection screen, untrusted-content wrapping and the lethal-trifecta check
(≈ 3 h). Course 3's M03/M04 reintroduce them from zero, its diagnostic has no "I did Course 1" path, and it calls the
idea "tríada letal" where Course 1 says "lethal trifecta". The overlap is useful reinforcement, but it is not
acknowledged, so a Course 1 graduate pays for it twice.

> **Builder instructions.** In `course-3-security/content/{en,es}/M00-start.md`, add a short "Coming from Course 1?"
> box: which Course 1 modules map to which Course 3 sessions, and that `./course diagnostic` will usually let them skip
> the M03 S1 and M04 S1 reading (not the labs). Use "tríada letal (*lethal trifecta*)" in both courses.

### I-3 — MAJOR (Courses 1 and 3, site) · the multiple-choice key is guessable — **partly fixed**

**Run** (script over the quiz data): the correct option is the **longest** in 30 of 34 Course 1 items and 23 of 26
Course 3 items (88 %; chance ≈ 34 %), and is **option B** in 32/34 and 21/26. Nothing shuffled the options. A learner
who picks "the longest, most qualified answer" scores ≈ 88 % without understanding, and spaced review then teaches
the letter. **Fixed:** the site (`c0e6acd`) and Course 3's CLI (`7512fc1`) now shuffle options on every showing
(tested on 18 answers in a browser). **Left:** the length cue, and Course 1's static `quiz.md` files, which still
list B first.

> **Builder instructions.** For every multiple-choice item in `course-1-ai-engineering/course/data/quiz.json` and
> `course-3-security/content/quizzes/*.json` where the correct option is the longest, rewrite the distractors so that
> at least one wrong option is as long and as qualified as the right one (a plausible misconception, stated with the
> same care), in both languages. Target: the correct option is the longest in no more than 40 % of items. Then
> regenerate Course 1's `quiz.md` files with options in a deterministic shuffled order (seed = question id), and
> re-run `build_study_data.py --check`.

### I-4 — MAJOR (Course 3) · "Node.js 20+" — the pinned promptfoo needs 22.22+ — **fixed** `59d0500`

**Query:** `npm view promptfoo@0.126.0 engines` → `node >=22.22.0`; Node 20 reached end of life on 2026-04-30
(endoflife.date). A learner on Node 20 passes every check until M10. README, M00, M10, `design.md` and the CLI now say
22.22+, and `course doctor` warns on older Node (**run** with a stub reporting v20.19.0).

### I-5 — MAJOR (Course 2) · two install commands did not work — **fixed** `6f2b115`

**Run/query:** `raw.githubusercontent.com/terraform-linters/tflint/master/install_linux.sh` → 404 (the README piped it
to `bash` with `curl -s`, so it failed silently and lab 8.4 failed later); `brew install tflint` → no such core
formula (formulae.brew.sh 404). Now: the pinned release zip on Linux (**run**: installs) and the project's own tap on
macOS.

### I-6 — MAJOR (Course 2) · Node 22 installed for a tool that declares Node ≥ 24.14 — **fixed** `f4cec98`

**Query:** `gitlab-ci-local@4.77.1` engines `node >=24.14.0`. It runs on 22 today with an `EBADENGINE` warning
(**run**), which is why the builder's run passed, but that is outside the tool's support. README now installs Node 24
(both sources return 200), `doctor` notes older Node.

### I-7 — MAJOR (Course 2) · `course doctor` said "Ready" on a host where the cluster cannot start — **fixed** `038bde7`

**Run:** on a cgroup v1 host it printed ✘ "Docker uses cgroup v1" and then "Ready. Next: course start 0.1". It now
blocks Ready unless the documented `COURSE_KIND_CGROUPV1=1` is set.

### I-18 — MAJOR (Course 2) · lab 7.4 failed with the reference pipeline — **fixed** `2ef8cd0`

**Run:** `deploy-staging` stopped at `Error: repo chart not found`. `ci_lab74_files` (`bin/lib.sh`) copied the chart
into the lab repo after its first commit, and gitlab-ci-local copies only committed files into a job. The lab never
tells the learner to `git add chart`, so a correct pipeline failed. Same bug the builder fixed for 12.1; same fix.

### I-19 — MAJOR (Course 2) · lab 10.4 failed a correct fix during rollout lag — **fixed** `8f97059`

**Run:** twice, deterministically, "chat through the edge fails" with every other check green. By hand: right after
`rollout status`, a terminating pod in Traefik's endpoints returns 502 for a few seconds. On the game-day lab — the
most stressful one — a learner who had fixed all four faults would be told NOT YET. The check now retries for 30 s.

### I-20 — MINOR (Course 2) · lab 5.3's chat check races the pod restart it just caused — **fixed**

**Run** (with the sandbox CA patch the builder documented): 6 of 7 checks passed; the last failed with
`Connection refused (ollama.ollama.svc.cluster.local:11434)`. The checker deletes `ollama-0`, waits until
`ollama list` answers through `kubectl exec`, then chats through the gateway. `exec` works as soon as the container
serves, but the Service only gets an endpoint after the readiness probe passes, so the call is refused. The checker
now waits up to 90 s for a ready endpoint first; re-run: 7/7, the in-cluster model answered "hello! hello, how can I
help you today?".

### I-8 — MINOR (site) · four accessibility defects — **fixed** `3b2c1b9`

**Run** (axe-core, WCAG 2.1 AA + best practice, iPhone 13, light and dark): progress bars without an accessible name;
code blocks and figures that scroll sideways on a phone but could not be reached by keyboard; Mermaid's dark-theme
edge labels at 4.43:1. Re-run: 0 violations.

### I-9 — MINOR (site) · leak-scanner blind spots — **fixed** `cfb6072` (one left)

**Run:** with secrets planted in a lesson, the flag was caught but `sk-ant-api03-…`, `sk-proj-…` and `AIza…` keys
reached `dist/`; the scanner also stopped at the first match per rule, so an allowed placeholder could hide a real
value. Rules added, all matches checked, `.svg`/`.xml` scanned. **Left:** a pasted solution fragment is not detected.
A fingerprint of solution-only lines would catch it, but it also flags 24 lines that Course 2's third hints reveal *by
design*, so it needs a decision first.

> **Builder instructions.** Decide whether hint 3 may quote solution lines. If not, add to `site/lib/leaks.mjs` a rule
> that collects lines of ≥ 45 characters that appear only under `solutions/` or `labs/*/solution/` and fails the build
> if any appears in `dist/`, with an allowlist file for intentional quotes.

### I-10 — MINOR (site) · Spanish pages showed an English banner — **fixed** `7e61701`

**Run:** the two `untranslated` strings in `site/lib/ui.mjs` were swapped; 8 Spanish pages showed English.

### I-11 — MINOR (Course 3) · false friend *redactar* for "redact", 6 places — **fixed** `0a794bb`

**Read.** See `spanish-review.md`.

### I-12 — MINOR (Course 3) · the Spanish README was missing its module map — **fixed** `46df4fd`

### I-13 — MINOR (Courses 1, 3) · READMEs pointed to the superseded per-course sites — **fixed** `e99ed03`, `46df4fd`

### I-14 — MINOR (series) · dead links — **fixed** `76fa83a`, `adb3e17`

**Run** over 359 external URLs: 2 Gateway API doc paths moved (fixed), 2 research PDFs gone (DOI / archive pointer
added), 1 job posting gone (410, expected for a posting); the tflint script is I-5. 33 others returned 403/429 to an
automated client (GitHub through this sandbox's scoping, OWASP, npm, DOI.org) and are **not** evidence of rot; the
remaining non-200s are placeholders and in-cluster hostnames, not links. One Payscale URL containing parentheses
was cut by the extractor and was not checked.

### I-15 — MINOR (site) · Mermaid pages weigh ≈ 620 KB — **left**

**Run:** pages with a Mermaid diagram pull 32 requests and ≈ 620 KB (a 381 KB ELK layout chunk among them) and take
≈ 7 s to finish on slow 4G, though LCP is still under 0.7 s because the text paints first.

> **Builder instructions.** Render Mermaid to inline SVG at build time (e.g. `@mermaid-js/mermaid-cli` in
> `build.mjs`), in a light and a dark variant switched by `prefers-color-scheme`, and drop the runtime import.

### I-16 — MINOR (Course 2) · "first lab in 15 minutes" is not realistic on a fresh machine — **left**

**Run/estimate:** the README installs nine tools plus Docker; for this learner on a fresh Windows laptop that is
≈ 60–90 minutes including WSL2's restart and Docker Desktop's download (§8).

> **Builder instructions.** Change the heading to "From clone to your first lab" and state "≈ 15 min if the tools are
> installed; ≈ 1–1.5 h on a fresh machine (most of it downloads)". Consider a devcontainer with the pinned tools.

### I-17 — MINOR (series) · term disagreements between courses — **left**

*tenant / inquilino / clientes, lethal trifecta / tríada letal, tarjetas / flashcards, checker, feedback.* Proposals
with file:line are in `spanish-review.md`.

### Known issues from the second pass

| Id | Status after this pass |
|---|---|
| B1 | confirmed by running; narrowed for Course 2; proposal and script in §7 |
| B4′ | **reopened, then closed again.** Re-run here lab by lab: two labs the committed record lists as OK failed (I-18, I-19); both fixed and re-run OK, and an addendum was added to `course-2-platform/evaluation/self-check.md` |
| C3-1 MEAI "10.x" | **fixed** `e76aa18` |
| C3-2 `*.html` links | **fixed** `979ba88` (40 links, every target checked) |
| C3-3 missing self-check | **fixed** `9a59142` (written from what was run) |
| C1-1 xunit runner 3.1.5 | **fixed** `d027b56` (4.0.1; `verify` passes). xunit v2 → v3 left: it changes every lab's test project |
| S-1 superseded sites | Node part fixed (`59d0500`); READMEs no longer link the old sites. **Left:** deleting `course-1-ai-engineering/site/`, `course-3-security/site/` and their two Vercel projects |
| S-2 glossary only from Course 3 | **left.** Writing ~20 definitions for Courses 1–2 is content work |

---

## 4. Teaching quality

**Objectives vs practice vs checks (read).** Every objective in the three `design.md` files has both a hands-on
activity and an automated check. The only objectives whose *explain* half is measured by recall alone are C1 O1.1
(tokens, temperature — a live experiment plus quiz, as the design itself says) and the "explain why" clauses of
C2 O3, O9, O11 and O15. That is acceptable: the doing half is script-checked.

**Checkers that can be passed without the objective (read).** I looked for them in the break-fix and writing labs.
Course 2's 10.4 game-day checker requires the named sections, ≥ N root causes and action items, timestamps, and
rejects blame wording; it cannot judge quality, but it cannot be passed by an empty file either. Lab 0.1 checks only
placeholders and four if–then rules, which fits its purpose. No starter passes its checker anywhere I ran.

**Quizzes.** See I-3: the automated checks are excellent, the multiple-choice items are not. Short-answer and scenario
items (31 in Course 3, 29 in Course 1, all 109 in Course 2) do test understanding.

**Biggest jump per course (read).**
- *Course 1:* M06 gateway core (7 h, four mechanisms — routing, fallback, rate limiting, caching — in one module).
  Earned: each is a separate step with its own tests.
- *Course 2:* M3 → M4 (first cluster, then probes/HPA/StatefulSet/Gateway API in one module, 7 h), and M7 GitLab CI
  (8 h, a new toolchain). M7 is the one I would split: the toolchain setup is the hard part, not the YAML.
- *Course 3:* M04 (4.5 h, the first completion problem, four controls). Earned, and the lesson scaffolds it.

**Overlap (read).** Course 1 M10 ↔ Course 3 M03/M04: accidental, ≈ 2–3 h repeated (I-2). Course 1 M07 ↔ Course 2 M10:
deliberate and complementary — Course 1 *emits* telemetry, Course 2 *collects and queries* it; they even share metric
names.

**Retrieval and spacing (read).** Every module in all three courses ends in retrieval questions; warm-ups pull from
earlier modules; each course has spaced review (`course review`, site cards with 1/3/7/16/35-day intervals). No module
only reads.

**Diagnostics (read/run).** Course 2's `course skip` is enforced by a gate lab. Course 3's diagnostic is
answer-graded (16 scenario questions, "x" for don't know) and still asks for the lab as a test-out. Course 1's is
honour-based: it tells the learner to confirm by making the lab green in 30 minutes, but nothing enforces it.

---

## 5. Test validity — every lab, starter and solution

### Course 1 (`lab.cs verify`, **run** twice)

| Step | Starter (tests failing) | Step | Starter | Step | Starter |
|---|---|---|---|---|---|
| 01.1 | 5/5 | 04.2 | 5/5 | 08.3 | 5/5 |
| 01.2 | 7/7 | 05.1 | 2/4 | 09.1 | 10/10 |
| 02.1 | 7/7 | 05.2 | 1/1 | 09.2 | 5/5 |
| 02.2 | 8/8 | 06.1 | 13/13 | 09.3 | 3/4 |
| 02.3 | 8/10 | 06.2 | 3/3 | 10.1 | 12/14 |
| 03.1 | 5/5 | 06.3 | 2/6 | 10.2 | 11/15 |
| 03.2 | 4/4 | 07.1 | 4/4 | 10.3 | 3/4 |
| 03.3 | 4/4 | 07.2 | 5/8 | 11.1 | 2/3 |
| 04.1 | 3/4 | 08.1 | 7/7 | 11.2 | 4/6 |
| | | 08.2 | 4/4 | E1 | 3/3 |

Every step fails on its starter. Solutions, cumulatively: lab 01 12/12, 02 25/25, 03 13/13, 04 9/9, 05 5/5, 06 22/22,
07 12/12, 08 16/16, 09 19/19, 10 33/33, 11 14/14, E1 3/3; full reference 183/183; review kata 4/4 defects caught.
Where a starter passes some of a step's tests (e.g. 06.3: 4 of 6), the step as a whole still fails, which is what `check` reports to the learner.

### Course 3 (`./course verify-reference`, **run**)

| Lab | Starter | Solution | | Lab | Starter | Solution |
|---|---|---|---|---|---|---|
| L01 | template fails | passes (12 components, 16 threats) | | L06 | 1/5 | 5/5 |
| L02 | template fails | 10/10 mapped | | L07 | 2/5 | 5/5 |
| L03 | 1/4 | 4/4 | | L08 | 1/4 | 4/4 |
| L04 | 1/5 | 5/5 | | L09 | 0/6 | 6/6 |
| L05 | 2/8 | 8/8 | | L11 | template fails | passes |
| L10 (promptfoo) | 2 pass / 10 fail | 12 / 0 | | All | — | 37/37 |

### Course 2 (`bin/course selftest <lab>`, **run** one lab at a time)

Starter must fail, solution must pass. Times are the self-test's own (setup + both runs). 0.1–1.4 come from the first
run, after the sandbox image-store fix; everything else from a second run on a fresh cluster.

| Lab | Result | Time | | Lab | Result | Time |
|---|---|---|---|---|---|---|
| 0.1 | OK | 0 s | | 6.5 | OK | 431 s |
| 1.1 · 1.2 · 1.3 · 1.4 | OK | 8 · 23 · 4 · 43 s | | 7.1 · 7.2 · 7.3 | OK | 39 · 84 · 25 s |
| 2.1 · 2.2 | OK | 144 · 71 s | | **7.4** | **BROKEN → fixed** (`2ef8cd0`), then OK | 92 s |
| 3.1 · 3.2 · 3.3 | OK | 17 · 302 · 26 s | | 7.5 | manual (GitLab.com account) | — |
| 4.1 · 4.2 · 4.3 · 4.4 | OK | 100 · 79 · 94 · 44 s | | 8.1 · 8.2 · 8.3 · 8.4 · 8.5 | OK | 118 · 152 · 45 · 17 · 32 s |
| 5.1 · 5.2 | OK | 160 · 159 s | | 9.1–9.4 | manual (AWS, paid); 9.1 and 9.3 `terraform validate` OK | — |
| 5.3 | 6 of 7 → **fixed** (I-20), then OK, 7/7 with a real model answer (sandbox CA patch) | 1024 s | | 10.1 · 10.2 · 10.3 | OK | 417 · 338 · 388 s |
| 6.1 · 6.2 · 6.3 · 6.4 | OK | 126 · 169 · 272 · 19 s | | **10.4** | **BROKEN → fixed** (`8f97059`), then OK twice | 94 · 92 s |
| | | | | 11.1 · 11.2 · 12.1 | OK | 74 · 152 · 116 s |

**The committed record was stale for two labs.** `course-2-platform/evaluation/self-check.md` (2026-12-02) lists 7.4
and 10.4 as OK. Here both failed with the reference solution, deterministically, for reasons that are not
sandbox-specific:

- **7.4:** the deploy jobs failed with `Error: repo chart not found`, because the chart was copied into the lab repo
  after its initial commit and gitlab-ci-local copies only committed files into a job — the exact bug the builder had
  fixed for 12.1 but not here. A learner with a correct pipeline would fail too. Fixed.
- **10.4:** "chat through the edge fails" with every other check green, including `/readyz` through the same edge.
  Reproduced by hand: right after `rollout status` returns, a terminating pod still in Traefik's endpoints answers
  502; seconds later chat returns 200 every time. The checker now waits up to 30 s, as 5.1's does. Fixed.

The builder's own environment may have hidden both (an older checkout of the lab repo for 7.4, timing luck for 10.4).
I-1 (setup failing silently when the gateway image does not build) was found on the first, discarded run.

---

## 6. Fact check — 34 claims

C = correct, O = outdated, W = wrong. "run" = also compiled or executed against the pinned version.

| # | Claim (where) | Result | How | Source, date |
|---|---|---|---|---|
| 1 | .NET 10 is LTS, supported to Nov 2028 (C3 design, C1) | C | query | endoflife.date: EOL 2028-11-14 · 2026-12-02 |
| 2 | Targeting .NET 10 rather than 11 is right for a course | C | query | .NET 11 released 2026-11-10, STS · endoflife.date |
| 3 | Microsoft.Extensions.AI 11.0.1 is current (C1) | C | query + run | nuget.org · C1 `verify` compiles and passes |
| 4 | "Microsoft.Extensions.AI (10.x for .NET 10)" (C3 own-gateway) | O → fixed | query | nuget.org 11.0.1 |
| 5 | OllamaSharp 5.5.2 (C1) | C | query + run | nuget.org · live tests 3/3 against Ollama |
| 6 | ModelContextProtocol 2.4.0 (C1, C3) | C | query + run | nuget.org · C1 lab 05, C3 L06 pass |
| 7 | Microsoft.Agents.AI 1.28.0 (C1 E1) | C | query + run | nuget.org · E1 3/3 |
| 8 | OpenTelemetry .NET 1.21.0 (C1, C2) | C | query + run | nuget.org · C1 lab 07 passes |
| 9 | xunit.runner.visualstudio 3.1.5 (C1) | O → fixed | query + run | nuget.org 4.0.1 · `verify` passes on 4.0.1 |
| 10 | xunit.v3 4.0.3 (C2, C3) | C | query + run | nuget.org · C3 37/37 |
| 11 | ASP.NET test packages 10.0.15 (C2, C3) | C | query | latest 10.0.x on nuget.org (11.0.0 is for .NET 11) |
| 12 | MCP spec revision 2026-07-28 is current | C | query | `schema/draft/schema.ts` LATEST_PROTOCOL_VERSION · modelcontextprotocol.io/specification/2026-07-28 → 200 |
| 13 | OWASP LLM Top 10 **2026** edition and its order (C3) | C | query | GenAI-Security-Project/GenAI-LLM-Top10 README: "Current release: 2026 — published August 4, 2026". Note: genai.owasp.org/llm-top-10/ still shows the 2025 list |
| 14 | OWASP Top 10 for Agentic Applications published 9 Dec 2025 | C | query | genai.owasp.org resource page ("December 9, 2025"). The ten names did not render; they remain from a secondary source, as the course says |
| 15 | MITRE ATLAS 2026.11: 235 techniques+subs, 44 mitigations, 85 case studies | C | query | atlas-data CHANGELOG, 2026-11-27: 137 + 98, 44, 85 |
| 16 | kubectl / Kubernetes v1.37.3 | C | query + run | dl.k8s.io stable.txt · installed and used |
| 17 | kind v0.33.0 | C | query + run | proxy.golang.org, 2026-08-26 |
| 18 | Helm v4.3.2 | C | query + run | get.helm.sh; proxy.golang.org 2026-11-13 |
| 19 | Gateway API v1.7.0 | C | query + run | proxy.golang.org, 2026-10-29 |
| 20 | Terraform 1.17.2 | C | query + run | checkpoint-api.hashicorp.com · `validate` on M9 |
| 21 | OpenTofu 1.13.11 | C | query | proxy.golang.org, 2026-11-30 |
| 22 | Ollama 0.40.19 | C | query + run | proxy.golang.org, 2026-11-26 · used for all live runs |
| 23 | promptfoo 0.126.0 | C | query + run | npm (modified 2026-11-18) · ran the L10 suite |
| 24 | garak 0.17.1 | C | query | PyPI, uploaded 2026-10-16 |
| 25 | PyRIT 1.2.1 | C | query | PyPI, uploaded 2026-11-16 |
| 26 | "Node.js 20+" for M10 (C3) | W → fixed | query | npm engines `>=22.22.0`; Node 20 EOL 2026-04-30 |
| 27 | Node 22 for gitlab-ci-local 4.77.1 (C2) | W → fixed | query + run | npm engines `>=24.14.0` |
| 28 | tflint `install_linux.sh` (C2 README) | W → fixed | run | 404 |
| 29 | `brew install … tflint` (C2 README) | O → fixed | query | formulae.brew.sh 404; tap README |
| 30 | marked 18.3.0 (site) | O → fixed | query | npm 18.4.0 |
| 31 | Mermaid 12.2.0 (site) | O → fixed | query + run | npm 12.4.1 · renders in light/dark |
| 32 | L03 attack success "typically 20–60 %" with qwen2.5:3b (C3 M03) | C | run | 3/10 = 30 % |
| 33 | L04 "a realistic ~40 % ASR" (C3 design D20) | C | run | 3/10 = 30 % (95 % CI ≈ 11–60 %) |
| 34 | AWS M9 costs ≈ US$0.30–0.35/h, ≈ US$230–250/month forgotten (C2 M9) | C | read | internally consistent (×730 h); list prices not re-queried |

---

## 7. Capstone conformance checklist (proposal for B1)

What a gateway must serve to be usable by all three courses. "Needed by" is from the code, not the docs
(**read**), and each row was probed on all three gateways (**run**).

| # | Item | Needed by | C1 | C2 | C3 |
|---|---|---|:-:|:-:|:-:|
| 1 | `GET /healthz` → 200 (JSON with `model`) | C2 default liveness probe; C3 `course attack`, `course up`, CI | ✘ | ✔ (no `model`) | ✔ |
| 2 | `GET /readyz` → 200, 503 when not ready | C2 default readiness probe and `gw_ready` | ✘ | ✔ | ✘ |
| 3 | `GET /health/live`, `GET /health/ready` | C1 contract; C2 `values-course1.yaml` | ✔ | ✔ | ✘ |
| 4 | `POST /v1/chat/completions`, OpenAI request/response shape | C2 checkers (fallback exists), C3 promptfoo + `course attack` (no fallback) | ✘ | ✔ | ✔ |
| 5 | `stream: true` → SSE ending in `data: [DONE]` | C2 lab 5.1 | ✘ | ✔ | ✘ |
| 6 | `POST /v1/chat` (Course 1 shape) | C1's own labs only | ✔ | ✘ | ✘ |
| 7 | `Authorization: Bearer <key>`; no key → 401 | all | ✔ | ✔ | ✔ |
| 8 | Listens on 8080 in a container (`ASPNETCORE_URLS=http://+:8080`) | C2 chart | ✔ (via C2's Dockerfile) | ✔ | n/a (local only) |
| 9 | `OTEL_EXPORTER_OTLP_ENDPOINT`, `OTEL_SERVICE_NAME`; counters `gateway.tokens`, `gateway.cost` | C2 M10, 12.1 | ✔ (read) | ✔ | — |
| 10 | Readiness turns 503 on SIGTERM before shutdown | C2 4.1 (advisory) | ✘ (read) | ✔ | — |

`evaluation/conformance/check-gateway.sh <url> <key>` checks rows 1–7 against a running gateway, names the course
that breaks for each failure, and exits non-zero if a required row fails. Results today: **Course 2 conforms**
(2 advisory warnings); **Course 1** fails rows 1, 2, 4; **Course 3** fails rows 2, 3. The smallest change that makes
all three conform is aliases, not redesign — see B1's builder instructions.

---

## 8. Time budget

| | Minimum path | Weeks at 12–18 h/week | Fits 4–6 weeks? | Checked |
|---|---|---|---|---|
| Course 1 | 53 h | 2.9–4.4 | yes | module hours sum to 53 (read) |
| Course 2 | 63 h (+14 optional) | 3.5–5.3 | yes, at the low end of the pace only barely | module hours sum to 63 (read) |
| Course 3 | 46 h (66 full) | 2.6–3.8 | yes | 45.5 h + M00 (read) |
| C1 → C2 or C1 → C3 (the README's path) | 116 h / 99 h | 6.4–9.7 / 5.5–8.3 | — | |
| All three | 162 h | 9–13.5 | — | |

**Setup, in human time for this learner** (estimated from the runs here, with downloads added):
Course 1 clean clone to a failing first test — ≈ 15–25 min with .NET already installed (doctor took 8–19 s, the
first `check` restores packages for 1–3 min); Ollama and the 1.4 GB model add ≈ 10 min. Course 3 to the first flag —
≈ 20–30 min (the 1.9 GB model is the slow part; the model answered in 23 s here on 4 CPU cores, so expect 30–60 s on a
laptop, as the README says). Course 2 to the first lab — ≈ 15 min with the tools in place, **≈ 60–90 min on a fresh
Windows laptop** (WSL2 + restart, Docker Desktop, nine tools), I-16.

**What to cut if the learner falls behind:** in Course 2, make 6.3 (Kustomize) optional — Helm in 6.1–6.2 covers the
objective a learner is hired for — and shorten M7 by giving 7.3 (templates) as a worked example. In Course 3, let
Course 1 graduates skip the M03 S1 and M04 S1 reading (I-2). Nothing in Course 1 should be cut.

---

## 9. Safety, cost and privacy

- **Secrets (run):** none in 1,082 tracked text files; the one AWS-shaped key is AWS's documented example.
- **Targets (run/read):** every attack target in Course 3's fixtures, labs, gateway and MCP server is localhost or
  `*.example`. The only other host found was in untracked build output (SourceLink).
- **Vulnerable gateway labelled everywhere (read):** README (EN/ES), course home (EN/ES), M00. The course home on the
  site said "intentionally vulnerable" but not "never deploy or expose it"; **fixed** `2c7c558`.
- **Paid steps (read/run):** Course 2 M9 states hourly, per-session and forgotten-for-a-month costs, ends every session
  with `course aws teardown` and a leftovers scan; its Terraform validates. Course 1 E3 is optional and marked.
- **Organisation-specific content:** none found.

---

## 10. Job relevance

**Evidence (query, web search, postings dated Aug–Nov 2026):** NTT DATA "AI Developer Sr (Remote) – MEX"; TOWA Software
"AI Engineer (Azure OpenAI / RAG / .NET)", Mexico remote (May 2026, likely closed); DaCodes "Applied AI Engineer – LLMs &
Agentic Systems", Mexico/LatAm (15 Nov 2026); Salvo Software "Lead AI Engineer", Mexico/US (29 Nov 2026); Pyramid
Consulting "AI Full-stack Developer", C#/.NET, Mexico (Aug 2026); several remote-LatAm DevOps roles (EKS, Terraform,
GitLab CI/GitHub Actions; one asks for "exposure to infrastructure supporting AI/ML or LLM-based applications");
CrowdStrike "Sr. AI Security Engineer" (red-teaming LLM apps, RAG and agentic chains; NIST AI RMF); AgenticJobs.dev
stats (3,929 developer postings, 2026-10-20 to 11-19: Claude Code named in 5.6 %, Cursor 3.8 %, Copilot 3.1 %).
These are aggregator listings and a single tracker, so treat frequencies as directional.

**What appears repeatedly and is covered:** RAG (chunking, embeddings, retrieval, citations) — C1 M08; agentic
systems and tool use — C1 M04/M05/E1, C3 M05/M06; evals — C1 M09; Kubernetes/Terraform/CI — C2; prompt injection,
red-teaming, OWASP LLM, MITRE ATLAS, PyRIT/garak, NIST AI RMF — C3.

**Missing or thin:** reranking (named in the DaCodes posting; C1 M08 mentions hybrid search but not reranking);
Python-first stacks (most Mexico AI postings are Python; C1's optional E2 covers only three labs); Azure-specific
services (Azure OpenAI / AI Search appear in the .NET postings; the course is deliberately provider-neutral); GPU
scheduling beyond a fake extended resource (C2 5.2 is a reasonable concept-level stand-in).

**AI coding agents — worth citing in an interview? Yes.** Course 1 M11 has a graded `AGENTS.md` and a mutation-style
review kata (your tests must catch planted defects in an agent's change), which is a concrete, demonstrable skill that
matches the postings that name Claude Code/Cursor. It is 3 hours; it is a credible line on a CV, not a specialism.

---

## 11. Where this learner would actually give up

**In Course 2, between the README and lab 3.1 — on a Windows laptop.** Everything before that point is a promise
("15 minutes"); everything after it is rewarding. In between, the learner installs WSL2 and restarts, installs Docker
Desktop and gives it 6 GB, installs nine more tools (two of whose commands were broken until today, and one at a Node
version its own tool does not support), and then creates a kind cluster whose failure modes (cgroup v1, a TLS proxy at
work, memory) surface as long stack traces. This review hit three of those failure modes in a Linux container with
root access; a learner after a full day of work, on a laptop, with 2–3 hours, would hit at least one and has no
quick path back. Course 2 is also where Course 1's gateway is supposed to plug in, and it only does through an
adapter kit the learner has to find.

**What to do about it, in order:** (1) ship a devcontainer (or `bin/course setup`) that installs the pinned tools and
runs `doctor`, so setup is one command; (2) make `doctor` check versions, not presence (started in this pass for Node);
(3) make failed setup say *why* (I-1); (4) put an honest time on the README (I-16); (5) give Course 2's lab 1.1 a
"you are here: 3 of 43 labs, the hardest setup is behind you" moment, because motivation is lowest exactly there.

The runner-up give-up point is the **series switch itself**: the learner finishes Course 1 proud of a gateway and,
in Course 3, finds that none of the tools talk to it (B1). Fixing B1 turns the series' weakest moment into its best.

---

## 12. The five changes that would most improve learning outcomes

1. **Make the capstone contract real (B1).** Add the three aliases to Course 1, two to Course 3, adopt the §7
   checklist as the contract, and run `check-gateway.sh` in CI for all three gateways. It is the reason the series
   exists, and it is ≈ a day of work.
2. **Fix the multiple-choice items (I-3).** Rewrite distractors so the right answer is not the longest; the shuffle
   from this pass removes only the position cue. Retrieval practice is the backbone of all three designs, and a
   guessable key quietly turns it into recognition.
3. **One-command setup for Course 2 (§11).** A devcontainer or `bin/course setup` with the pinned versions, version
   checks in `doctor`, and a readable error when the gateway image does not build (I-1).
4. **Connect the courses for the learner who takes them in order (I-2, S-2, I-17).** A "Coming from Course 1?" path
   in Course 3's diagnostic, glossary terms from Courses 1 and 2, and one Spanish term for each shared idea.
5. **Pre-render Mermaid and keep the site fast on a phone (I-15)**, so the review habit — opening a lesson or a card
   deck on the bus — never waits 7 seconds.
