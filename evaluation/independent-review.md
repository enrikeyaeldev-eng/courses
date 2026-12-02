# Independent review — all three courses

> ## Note from the third, final pass (2026-12-02) — read [`final-review.md`](final-review.md) first
>
> This review was static. The final pass **ran** the courses (Course 1 `verify` + live evals, Course 2 `selftest`,
> Course 3 `verify-reference` + live attacks, the site build, an axe audit and a browser test of the site). Against
> the findings below:
>
> - **Confirmed by running:** B1 (the Course 1 gateway returns 404 on `/v1/chat/completions`, `/healthz` and
>   `/readyz`), every pinned-package version in §5, MITRE ATLAS 2026.11, the MCP revision, and Course 3's
>   starter-fails/solution-passes record (reproduced row for row).
> - **Narrowed:** B1 is smaller for Course 2 than stated here. Course 2 already ships an adapter
>   (`platform/course1/`, `gw_chat`/`gw_ready` fallbacks), and the Course 1 image built with it answers correctly.
>   The break is real for Course 3 (promptfoo and `course attack`) and for Course 2's *default* chart values.
> - **Fixed:** C3-1, C3-2, C3-3, C1-1, and the Node part of S-1. S-2 and the rest of S-1 are left to the maintainer.
> - **Reopened, then fixed:** B4′. Re-running `course selftest`, labs 7.4 and 10.4 failed with their reference solutions
>   although Course 2's record listed them as OK; both are fixed.
> - **Overturned:** "Course 3 is ready after two small fixes". It also told learners to use Node 20+, but its pinned
>   promptfoo needs Node 22.22+ (fixed). Course 2 had the same kind of error (Node 22 against gitlab-ci-local's
>   ≥ 24.14), plus a dead tflint install command (fixed).
> - **Missed by this review:** the multiple-choice answer key is guessable (right answer longest in 88 % of items,
>   and option B in 53 of 60), a false friend in Course 3's Spanish, swapped Spanish/English site strings,
>   four site accessibility defects, and leak-scanner blind spots. All are in `final-review.md`.
>
> The text below is unchanged from 2026-12-01/02 except for this note.

Reviewed: 2026-12-01. **Revised the same day** — see the note directly below. Reviewer did not build any of the three courses.
Scope: `course-1-ai-engineering/`, `course-2-platform/`, `course-3-security/`, and the new unified reading site at `site/`.

**Review mode: static.** By the requester's instruction, no course command, lab, test or checker was executed.
Every finding below is either **verified by reading** (source compared against source, in this repo),
**verified by query** (package registry or release API called directly from this session), or
**verified in a browser** (the new reading site only, rendered with Playwright).
Nothing was guessed. Section 2 lists what could not be checked and why.

> ## Revision note — Course 2 was completed mid-review
>
> This review was first written against a Course 2 that had 25 labs and no reading material.
> While it was being written, `origin/main` gained bilingual lesson pages for all 13 modules,
> quizzes, flashcards, a README, a CAPSTONE contract, and labs 5.3, 6.5, 8.1–8.5, 9.1–9.4,
> 10.1–10.4, 11.1–11.2 and the capstone — **43 labs in total**.
>
> **Issues B2, B3 and most of B4 are therefore resolved** and are kept below only so the record
> is honest about what was found and when. Section 4 marks each one. The Course 2 verdict,
> its scores, and the teaching and time sections have been rewritten against the current tree.
> What I verified after the merge is listed in B4′. Nothing else in this review changed:
> the capstone-contract blocker (B1) and every fact-check result still stand.

---

## 1. Verdict

**Course 1 — Build the gateway: yes.** Recommend it as it stands. It is accurate, current to the day,
fully bilingual, has a real automated grader behind every lab, a clean clone-to-first-lab path,
and a minimum path that fits the learner's 4-week window. One capstone-contract problem (issue B1)
and two minor currency nits are the whole list.

**Course 2 — Deploy and run it: yes, with one gap.** Now complete: 13 bilingual lesson pages,
43 labs with checkers, 109 retrieval questions, 82 flashcards, a README and a CAPSTONE contract.
Its research report is the most rigorous of the three and every version claim in it checks out.
The one remaining gap is verification: it has **no `evaluation/` record and no CI workflow**, so
unlike Courses 1 and 3 nothing proves its 43 checkers still fail on the starter and pass on the
solution. `bin/course selftest` exists to do exactly that — wire it into CI (B4′).

**Course 3 — Attack and secure it: yes, with two small fixes.** The strongest assessment design of
the three: a worst-case model simulator makes security tests deterministic, and a generated
`verify-reference.md` records starter-fails/solution-passes for every lab. Its red-team tool
versions are exactly current. Fix the one outdated package claim (C3-1) and the GitHub-unreadable
links (C3-2) and it is ready.

**The series as a whole: the capstone contract does not hold.** Courses 2 and 3 both expect an
OpenAI-shaped `POST /v1/chat/completions`; Course 1 — which *defines* the contract — builds
`POST /v1/chat` with a different response shape, different health paths and a different
configuration schema. A learner cannot drop their Course 1 gateway into Course 2 or 3 as the
READMEs promise. This is the single highest-value fix in the repository (issue B1).

---

## 2. What could not be run or checked, and why

| Not done | Why |
|---|---|
| Every course command, lab, checker, test, `doctor`, `verify`, `verify-reference` | The requester asked for a content-and-dependency review, not an execution review |
| Live model behaviour; exploit success rates over 10+ runs (eval step 12) | Requires running Ollama and the vulnerable gateway. **Course 3's reported attack-success rates are therefore unverified** — they are read from `evaluation/verify-reference.md`, which is machine-generated and timestamped, but I did not reproduce it |
| Windows / PowerShell paths (`course.ps1`, `curl.exe`) and macOS | Linux container only |
| Any paid cloud step (Bedrock, AWS/EKS) | Never run paid steps. Reviewed by reading; see §9 |
| Job-postings comparison (eval step 9) | Web search hit its rate limit mid-review. **No job-market claim in this review is evidenced.** Section 8 reports only what the courses themselves cover |
| `terraform plan -destroy` against Course 2's IaC | Course 2's Terraform module (M8) does not exist to plan against |
| Human walkthrough timing from a clean clone | Not executed. Setup-time estimates in §10 are reasoned from the documented steps and the builders' own measurements, and are labelled as such |

Everything else below was checked directly.

---

## 3. Scores

| Criterion | C1 | C2 | C3 | Notes |
|---|:--:|:--:|:--:|---|
| Technical accuracy | 5 | 5 | 4 | 24 claims checked; one wrong (C3-1). C2's research table matched reality on every item I queried |
| Currency | 5 | 5 | 4 | Every pinned NuGet package is the current stable release. C3 carries one stale version claim; both sites pin `marked` a minor behind |
| Evidence-based design | 5 | 5 | 5 | All three cite learning research by principle number and tie format decisions to it |
| Hands-on practice | 5 | 5 | 5 | All 43 of C2's planned labs now exist, each with `starter/`, `solution/` and `check.sh` |
| Assessment quality | 5 | 3 | 5 | C3's worst-case-model design is the best of the three. C2 now has retrieval practice, but **nothing verifies its checkers** — no CI, no verification record (B4′) |
| Runs as written | 4 | 4 | 4 | C2's lesson pages and lab anchors now resolve. Nothing executed in this review, so all three are capped at 4 |
| Fit for this learner | 5 | 5 | 5 | None re-teaches C#, OOP, async, HTTP or SQL |
| Speed and scope | 5 | 5 | 5 | All three minimum paths are arithmetically correct and fit 4–6 weeks |
| Job-market relevance | — | — | — | **Not scored.** Could not verify against postings (§2) |
| Capstone continuity | 2 | 3 | 3 | Contract declared in C1 is not what C1 builds, and not what C2/C3 consume |
| Safety, cost and privacy | 5 | 5 | 5 | No secrets committed; attacks target only `*.example` and localhost; paid steps carry estimates and budget advice |

---

## 4. Issues, most important first

Each is written so it can be pasted straight to a builder agent.

### B1 — BLOCKER (series) · the capstone contract does not match any of the three gateways

**Where:** `course-1-ai-engineering/CAPSTONE.md` §"HTTP interface"; `course-1-ai-engineering/capstone/src/AiGateway/Chat/GatewayEndpoints.cs:29`; `course-2-platform/gateway/src/Gateway/Program.cs:122-207`; `course-3-security/gateway/src/AiGateway/GatewayHost.cs:118`.
**Verified by reading** — the three sources compared directly.

| | Course 1 (defines the contract) | Course 2 | Course 3 |
|---|---|---|---|
| Chat | `POST /v1/chat`, response `{content, usage}` | `POST /v1/chat/completions`, OpenAI shape | `POST /v1/chat/completions`, OpenAI shape |
| RAG | `POST /v1/rag/ask` | `/v1/rag/documents` + `/v1/rag/query` | `/v1/documents` |
| Liveness | `/health/live` | `/healthz` (+ alias) | `/healthz` |
| Readiness | `/health/ready` | `/readyz` (+ alias) | **none** |
| Provider config | `Gateway__Providers__<name>__Type/Endpoint/Model` | `Gateway__Provider`, `Gateway__DefaultModel` | — |
| Project path | `capstone/src/AiGateway` | `gateway/src/Gateway` | `gateway/src/AiGateway` |

Course 2's Kubernetes manifests probe `/readyz` (16 occurrences) and `/healthz` (9); a Course 1
gateway dropped into them would never become Ready. Course 3's `own-gateway.md` tells the learner
to rewrite the promptfoo provider block, which is honest but concedes the contract is not real.

> **Fix:** Make `CAPSTONE.md` describe what the courses actually consume, and make Course 1 build it.
> Specifically: (1) add `POST /v1/chat/completions` to the Course 1 gateway with the OpenAI-compatible
> request/response shape (`messages` in, `choices[0].message.content` out), keeping `/v1/chat` as an
> alias if you want the simpler teaching shape; (2) add `/healthz` and `/readyz` as aliases of
> `/health/live` and `/health/ready` in Course 1, and add a readiness endpoint to the Course 3
> gateway; (3) pick one provider-configuration schema and use it in all three — Course 1's nested
> `Gateway__Providers__<name>__*` is the richer one, so make Course 2's gateway and Helm values bind
> to it; (4) add a section to `CAPSTONE.md` listing, per course, exactly which endpoints and env vars
> that course reads, and a `capstone/contract-test` that any of the three gateways can be pointed at
> to prove it conforms. Update `course-3-security/content/{en,es}/own-gateway.md` once (3) is done.

### B2 — ~~BLOCKER~~ **RESOLVED** (Course 2) · every lab sent the learner to a file that did not exist

**Where:** all 25 of `course-2-platform/labs/*/lab.yaml` (`page:` field); `course-2-platform/bin/course:98`.
**Verified by reading** — all 25 `page:` values collected; `course-2-platform/content/` does not exist.

`course start 1.1` prints `Instructions: content/en/01-containers.md#lab-11`. That file, and the whole
`content/` tree, was never written. `design.md:85` also links `content/00-start-here.md`, and
`bin/course:98` contains the language-switch logic for `content/es/` pages that likewise do not exist.
The course has **no reading material at all**: no lesson text, no quizzes, no flashcards, no Anki deck,
no diagnostic — all of which `design.md` §1, §3 and §7 promise.

> **Resolved on `main`.** All 13 lesson pages now exist in both languages with the `#lab-NN`
> anchors the lab files reference, plus `content/data/quizzes.json` and `content/data/flashcards.json`.
> The unified site now publishes them directly; the placeholder generator was removed.
>
> *Original fix, kept for the record:* Write `course-2-platform/content/{en,es}/00-start-here.md` through `07-gitlab-ci.md`, one page
> per module, each with the anchors the lab files already reference (`#lab-11`, `#lab-12`, …). Follow
> the shape Course 3 uses: front matter (`title:`, `nav:`), a "why it matters" incident, short concept
> reading, then the lab, then retrieval questions. Add `content/data/quizzes.json` and
> `content/data/flashcards.json` in the same shape as `course-1-ai-engineering/course/data/*.json`
> (one entry per id with `en` and `es` objects) so the unified site picks them up — then register them
> in `site/lib/sources.mjs`, function `course2()`, which currently generates placeholder module pages
> from lab metadata. Until the pages exist, change the `page:` field to a path that does exist, or have
> `course start` say plainly that the lesson page is not written yet instead of printing a dead path.

### B3 — ~~MAJOR~~ **RESOLVED** (Course 2) · five of twelve modules and the capstone did not exist

**Where:** `course-2-platform/design.md` §2 (objectives O26–O38) and §4 (module map) vs `course-2-platform/labs/`.
**Verified by reading** — directory listing compared to the design's lab table.

Built: 25 labs across M0–M7. Missing: 5.3, 6.5, **8.1–8.5 (Terraform), 9.1–9.4 (AWS), 10.1–10.4
(operating it), 11.1–11.2 (platform engineering), and the capstone** — 20 of 45 planned labs and
13 of 38 learning objectives. `design.md` says "done" means a Terraform-declared, observable
deployment verified by `course check capstone`; none of that is buildable today.

> **Resolved on `main`.** Labs 5.3, 6.5, 8.1–8.5, 9.1–9.4, 10.1–10.4, 11.1–11.2 and 12.1 (capstone)
> now exist — 43 labs, each with `starter/`, `solution/` and `check.sh`. All 38 objectives are covered.
>
> *Original fix, kept for the record:* Either build M8, M10, M11 and the capstone (M9/AWS is optional and paid, so it can stay
> last), or publish a scoped version: retitle the course to what M0–M7 actually deliver
> ("containers to CI"), cut objectives O26–O38 from `design.md`, restate the minimum path as the
> 36 h those modules really cost, and say in the README which modules are planned but not written.
> Do not leave `design.md` promising a capstone the repository cannot produce.

### B4 — ~~MAJOR~~ **MOSTLY RESOLVED** (Course 2) · no README, no CAPSTONE.md, no self-check, no CI

**Where:** `course-2-platform/design.md` §8 (repository layout) vs the folder.
**Verified by reading.**

The layout block lists `README.md`, `CAPSTONE.md`, `content/`, `site/` and `evaluation/self-check.md`.
None exists. `platform/` is claimed to hold "addon manifests, observability stack, policies" and holds
only `charts/` and `kind/`. `bin/course aws` dispatches to `platform/aws/aws.sh`, which does not exist,
so the command fails outright. There is no `.github/workflows/course-2-*.yml`, so nothing keeps the
course honest the way Courses 1 and 3 are kept honest.

> **Mostly resolved on `main`.** `README.md`, `README.es.md`, `CAPSTONE.md` and `CAPSTONE.es.md` now
> exist; `platform/` now holds `aws/`, `observability/`, `golden-path/`, `guardrails/` and `course1/`
> alongside `charts/` and `kind/`, so `course aws` resolves. See **B4′** below for what is still open.
>
> *Original fix, kept for the record:* Add `course-2-platform/README.md` (clone → first lab in under 15 minutes, as Courses 1 and 3
> have), add a `CAPSTONE.md` that points at the shared contract rather than duplicating it, add
> `evaluation/self-check.md` recording what was actually run, and add
> `.github/workflows/course-2-ci.yml` that runs `bin/course selftest` on every push. Either implement
> `platform/aws/aws.sh` or remove the `aws` command from `bin/course` until M9 exists. Correct the
> `platform/` description in `design.md` §8 to what is there.

### B4′ — ~~MAJOR~~ **RESOLVED 2026-12-02** (Course 2) · nothing verified that its 43 checkers actually work

**Where:** no `course-2-platform/evaluation/`; no `.github/workflows/course-2-*.yml`.
**Verified by reading** — directory listing and workflow listing, after the merge.

Course 1 proves its labs with `lab.cs verify` and records the result in `evaluation/self-check.md`,
re-run weekly by `course-1-ci.yml`. Course 3 proves its labs with `course verify-reference` and
records the result in `evaluation/verify-reference.md`, re-run on every push by `course-3-ci.yml`.
**Course 2 has neither.** It has 43 `check.sh` files and a `bin/course selftest` command built to
exercise them, but no recorded run and no CI, so nothing catches the day a Kubernetes or Helm
release breaks a checker — which, for a course whose whole value is that the checkers are real, is
the weakest link left in the repository.

> **Resolved on `main`.** `course-2-ci.yml` now runs the self-test, and
> `course-2-platform/evaluation/self-check.md` records a clean-clone run: 38 of 38 automatable labs
> pass the starter-fails/solution-passes test, with 7.5 and 9.1–9.4 marked manual because they need
> a paid or personal account. The first run found **10 broken labs**, all since fixed — which is the
> evidence that this gap was real. All three courses now have CI and a verification record.
>
> *Original fix, kept for the record:* Add `.github/workflows/course-2-ci.yml` that runs `bin/course selftest` on push, on PR
> and weekly (mirror `course-1-ci.yml`'s schedule block, which already does this). Have `selftest`
> write its results to `course-2-platform/evaluation/selftest.md` in the shape of
> `course-3-security/evaluation/verify-reference.md` — one row per lab, "starter must FAIL" and
> "solution must PASS" — and commit that file so the state is visible without running anything.
> Then add `course-2-platform/evaluation/self-check.md` recording environment, what was run, fact
> checks and known gaps, as Course 1 does. Labs that need a live cluster or a paid AWS account
> should be marked skipped-in-CI rather than silently omitted.

### C3-1 — MAJOR (Course 3) · outdated package version, contradicting Course 1

**Where:** `course-3-security/content/en/own-gateway.md:51` and `course-3-security/content/es/own-gateway.md:51`.
**Verified by query** — `https://api.nuget.org/v3-flatcontainer/microsoft.extensions.ai/index.json`
returns latest stable **11.0.1**, which is also what `course-1-ai-engineering/capstone/Directory.Packages.props` pins.

The page says "**Microsoft.Extensions.AI** (10.x for .NET 10) are the mainstream .NET choices in late
2026". The 11.x line is current and is what the sibling course uses, so a learner following this page
would pin a superseded major.

> **Fix:** In both `content/en/own-gateway.md` and `content/es/own-gateway.md`, change
> "Microsoft.Extensions.AI** (10.x for .NET 10)" to "Microsoft.Extensions.AI** (11.x)" and add a
> sentence noting that Course 1 pins 11.0.1 in `capstone/Directory.Packages.props`. While there,
> confirm `Microsoft.Agents.AI` "1.x" still matches Course 1's pinned 1.28.0 — it does today.

### C3-2 — MINOR (Course 3) · 36 links break when the lessons are read on GitHub

**Where:** `course-3-security/content/{en,es}/index.md` (17 each) and `content/{en,es}/M00-start.md` (2 each).
**Verified by reading** — every relative link target resolved against the filesystem; 36 of 36 `.html`
targets are absent as written.

The lesson Markdown links to `M01-foundations.html`, `glossary.html`, `study-plan.html` and so on.
Those resolve on the built site but 404 on github.com, where the README sends readers
("Then read **[M00 · Start here](content/en/M00-start.md)**"). Course 1 has zero broken links by
comparison: it writes `.md` and lets its builder rewrite them.

> **Fix:** In `course-3-security/content/{en,es}/*.md`, change every in-course link from `X.html` to
> `X.md`. The site builders already rewrite `.md` → the right URL (`course-3-security/site/build.mjs`
> does it in `renderMd`, and the unified builder handles both forms), so nothing else needs to change.

### C3-3 — MINOR (Course 3) · README promises a self-check that was never written

**Where:** `course-3-security/README.md` §"Repository map" — `evaluation/  self-check and verification results`.
**Verified by reading** — `course-3-security/evaluation/` contains only `verify-reference.md`.

Course 1 has a candid `evaluation/self-check.md` listing ten problems found and fixed during the build.
Course 3 has no equivalent, so there is no record of what the builder tried and what broke.

> **Fix:** Write `course-3-security/evaluation/self-check.md` in the shape of
> `course-1-ai-engineering/evaluation/self-check.md`: environment and date, what was run and its
> result, fact checks, problems found and fixed, and known gaps. If no self-check was performed, say
> so in the README and remove the claim from the repository map.

### C1-1 — MINOR (Course 1) · test-runner package a major version behind

**Where:** `course-1-ai-engineering/capstone/Directory.Packages.props` — `xunit.runner.visualstudio` 3.1.5.
**Verified by query** — NuGet latest stable is **4.0.1**. Course 3 already uses 4.0.1 with xunit.v3.

Not wrong (3.1.5 pairs with xunit 2.9.3), but it is the only package in the repo that is not on its
current line, and the two courses now disagree about the test stack.

> **Fix:** Decide one test stack for the series. Preferred: move Course 1 to `xunit.v3` 4.0.3 with
> `xunit.runner.visualstudio` 4.0.1, matching Course 3, and run the full suite. If that is too large a
> change, leave it and add a line to `research/report.md` saying why Course 1 stays on xunit 2.x.

### S-1 — MINOR (series) · the two per-course sites pin an outdated `marked` and Course 3 allows an EOL Node

**Where:** `course-1-ai-engineering/site/package.json` (`marked` 18.2.0, `node 22.x`);
`course-3-security/site/package.json` (`marked` 18.2.1, `node >=20`).
**Verified by query** — npm latest `marked` is 18.4.0 (2026-11-30); endoflife.date gives Node 20 EOL
**2026-04-30**, already passed.

> **Fix:** These two sites are superseded by `site/` (see §11). Delete
> `course-1-ai-engineering/site/` and `course-3-security/site/`, repoint the Vercel projects at the
> repo root `site/`, and update the two course READMEs' "read it online" sections to the one URL. If
> you keep them, bump `marked` to 18.3.0+ and set `"node": ">=22"` in both.

### S-2 — MINOR (series) · no shared glossary and no cross-course review before this change

**Where:** Course 1 had no glossary; the two sites had no link to each other.
**Verified by reading** (and now fixed — see §11).

> **Fix (already applied, extend it):** the unified site merges Course 3's 31 glossary terms and
> serves a cross-course mixed review. Course 1 contributes no glossary terms. Add
> `course-1-ai-engineering/course/data/glossary.json` in the same shape as Course 3's
> `content/glossary.json` (a list of `{en: {term, definition}, es: {…}}`), covering at least: token,
> context window, temperature, embedding, chunk, `IChatClient`, tool call, MCP, RAG, eval,
> LLM-as-judge, structured output, streaming/SSE, fallback, rate limit, cache, cost per million
> tokens. Then add it to `course1()` in `site/lib/sources.mjs`.

---

## 5. Fact check — 24 claims

Everything marked **query** was checked by calling the registry or release API directly from this
session on 2026-12-01, which is the strongest evidence available without running the courses.

### Package versions pinned in the code (all **query**)

| # | Claim (where) | Source result | Verdict |
|---|---|---|---|
| 1 | Microsoft.Extensions.AI **11.0.1** (C1 props, README) | NuGet latest stable 11.0.1 | correct |
| 2 | Microsoft.Extensions.AI.OpenAI **11.0.1** (C1 props) | NuGet latest stable 11.0.1 | correct |
| 3 | OllamaSharp **5.5.2** (C1 props, README) | NuGet latest stable 5.5.2 | correct |
| 4 | ModelContextProtocol(.AspNetCore) **2.4.0** (C1 + C3) | NuGet latest stable 2.4.0 | correct |
| 5 | Microsoft.Agents.AI **1.28.0** (C1 props, README) | NuGet latest stable 1.28.0 | correct |
| 6 | OpenTelemetry\* **1.21.0** (C1 props, C2 research) | NuGet latest stable 1.21.0 | correct |
| 7 | Microsoft.NET.Test.Sdk **18.12.0** (C1 + C3) | NuGet latest stable 18.12.0 | correct |
| 8 | xunit.v3 **4.0.3** (C3) | NuGet latest stable 4.0.3 | correct |
| 9 | YamlDotNet **18.1.0** (C3 CLI) | NuGet latest stable 18.1.0 | correct |
| 10 | AWS.Bedrock.MEAI **1.1.3** (C1 props) | NuGet latest stable 1.1.3 | correct |
| 11 | Microsoft.Data.Sqlite / Mvc.Testing **10.0.15** (C3/C1) | Latest 10.0.x is 10.0.15 (11.0.0 is the .NET 11 line) | correct for net10.0 |
| 12 | xunit.runner.visualstudio **3.1.5** (C1 props) | NuGet latest stable 4.0.1 | **outdated** → C1-1 |
| 13 | Microsoft.Extensions.AI "**10.x** for .NET 10" (C3 own-gateway.md:51) | NuGet latest stable 11.0.1 | **wrong** → C3-1 |
| 14 | garak **0.17.1** (C3 M10, research) | PyPI latest 0.17.1, 2026-10-16 | correct |
| 15 | PyRIT **1.2.1** (C3 M10, research) | PyPI latest 1.2.1, 2026-11-16 | correct |
| 16 | promptfoo **0.126.0** (C3 M10, L10 configs) | npm latest 0.126.0, 2026-11-18 | correct |
| 17 | `marked` 18.2.0 / 18.2.1 (the two old sites) | npm latest 18.4.0, 2026-11-30 | slightly stale → S-1 |
| 18 | Node "20+" allowed (C3 site) | Node 20 EOL 2026-04-30 | **outdated** → S-1 |

### Platform and standards (all **query** unless noted)

| # | Claim (where) | Source result | Verdict |
|---|---|---|---|
| 19 | Kubernetes **1.37.3**, supported 1.37/1.36/1.35 (C2 research) | endoflife.date: 1.37.3 current; 1.34 EOL 2026-10-27 | correct |
| 20 | Helm **v4.3.2** (C2 research) | `get.helm.sh/helm-latest-version` → v4.3.2 | correct |
| 21 | Terraform **1.17.2** (C2 research) | releases.hashicorp.com → 1.17.2, 2026-11-11 | correct |
| 22 | OpenTofu **1.13.11** (C2 research) | endoflife.date → 1.13 latest 1.13.11 | correct |
| 23 | .NET 10 is LTS; **.NET 8 and 9 EOL 2026-11-10**; .NET 11 STS released 2026-11-10 (C1, C2) | endoflife.date: .NET 10 LTS, EOL 2028-11-14; 8 and 9 EOL 2026-11-10; 11 released | correct |
| 24 | Gateway API **v1.7.0** (C2 research; CRDs shipped in `platform/kind/`) | CRD file in repo is `gateway-api-v1.7.0-standard-crds.yaml` — **read only**, self-consistent | consistent |

### Known-changes checklist (eval step 4)

| Known change | Status I confirmed | Found by builder? |
|---|---|---|
| .NET version targeted | .NET 10 LTS correct; 8/9 EOL 2026-11-10 correct; .NET 11 exists and is STS | **Found independently.** C2 research cites both dates; C1 targets LTS deliberately |
| MCP spec revision **2026-07-28** (stateless, no initialize handshake, changed auth) | Confirmed: current revision, stateless core, initialize/session-id removed, authorization hardened | **Found independently.** C1 `research/report.md:87` and module 05; C3 `research/report.md:196` and M06. C1's server sets `Stateless = true` to match |
| Microsoft.Extensions.AI / Agent Framework status | MEAI 11.0.1, Agents.AI 1.28.0, both current | **Found** (C1). **Handled wrong in one place** (C3 own-gateway.md) → C3-1 |
| OWASP Top 10 for LLM Applications **2026 edition**, renumbered | Confirmed: 2026 edition published Aug 2026; top risks in the order C3 gives (prompt injection, sensitive info disclosure, excessive agency, supply chain, data/model poisoning) | **Found independently.** C3 M02 uses `LLM01:2026`…`LLM10:2026` and flags its own inference for LLM08 honestly |
| OWASP Top 10 for Agentic Applications | Confirmed as a companion list OWASP recommends reading alongside the LLM list | **Found.** C3 M02 lists ASI01–ASI10 |
| Kubernetes ingress: ingress-nginx retired March 2026, Gateway API recommended | Confirmed: retired March 2026, no further fixes or security patches; Gateway API recommended | **Found independently.** C2 research marks it `[verified]`, teaches Gateway API + Traefik, ships v1.7.0 CRDs, and says so in `platform/kind/traefik-values.yaml:2` |
| Terraform vs OpenTofu versions and differences | TF 1.17.2, OpenTofu 1.13.11 — both correct | **Found.** C2 research also documents BUSL vs MPL-2.0 and OpenTofu-only state encryption. *But M8 is not built, so none of it is taught* |
| Red-teaming tool versions (PyRIT, garak, promptfoo) | 1.2.1 / 0.17.1 / 0.126.0 — all exactly current | **Found.** C3 pins each one in the lesson commands |

**Result: 21 of 24 correct, 2 outdated, 1 wrong.** Every known change was found independently by at
least one builder; one is handled wrong in one file.

---

## 6. Test validity

The eval asks for each lab's checker to be run against starter and solution. **I did not run them.**
What I can report is what exists to be run, and what the builders recorded.

| Course | Starter/solution evidence | Read-only assessment |
|---|---|---|
| C1 | `evaluation/self-check.md` §1 reports `lab.cs verify` = VERIFY OK: every lab step fails on its starter, each lab passes using only earlier labs' solutions, full reference 183 passed / 0 failed, and the review kata catches 4/4 planted defects while the starter test catches 0/4 | 29 solution directories and 33 test files exist; `tools/lab.cs` implements `verify`; `course-1-ci.yml` runs it on push, PR and weekly. The design is right. **Unverified by me** |
| C2 | **Still none.** No `evaluation/`, no CI workflow, no `verify-reference` equivalent — the one part of Course 2 the completion pass did not cover | All 43 labs have `check.sh`, `starter/` and `solution/`. I read `labs/1.2-slim-harden/check.sh` in full: it is substantive — it asserts multi-stage structure, a chiseled non-root final image, correct restore-layer caching, and a `.dockerignore` — and would plainly fail on an empty starter. But **nothing proves this across the set**, and no CI keeps it true. See B4′ |
| C3 | `evaluation/verify-reference.md`, generated 2026-12-01, with a row per lab: starter passes 0–2 of N, solution passes N of N, verdict OK for all 11 rows plus the promptfoo suite (2/12 before, 12/12 after) | The strongest design of the three. Security tests run against `WorstCaseModel`, a simulator that obeys every instruction it sees, so a fix only passes if it holds against a fully fooled model — which removes model randomness from grading. 12 `[Trait("Lab", …)]` groups cover L03–L09. L00/L01/L02/L10/L11 are checked by artifact inspection in `tools/Course.Cli/Checks.cs` instead, which is appropriate for threat models and IR plans. `course-3-ci.yml` runs `verify-reference` on every push. **Unverified by me** |

**Deterministic/mock mode for model-dependent labs:** C1 grades offline against fakes
(`--filter "Category!=Live"`, no network) and keeps live model runs for measurement only.
C3 does the same via `WorstCaseModel`. Both handle this correctly — it is the right answer to the
eval's "repeatable results" requirement, and both arrived at it independently.

---

## 7. Teaching design

**What all three get right.** Each `design.md` ties its format choices to numbered principles in its
own `research/report.md` — worked examples that fade into completion problems and then to goal
problems, retrieval practice instead of re-reading, spacing, immediate feedback, break-fix debugging
as its own taught skill. This is not decoration: C3's M03 is explicitly labelled "worked example",
M04 "completion problem", M05 "goal + tiered hints", which is the fading sequence applied on purpose.
None of the three re-teaches C#, OOP, async, HTTP or SQL.

**Retrieval and spacing.** All three now carry it. C1: 63 questions across 12 modules, 54 flashcards,
a mixed-review page. C2: 109 questions (warm-ups *and* end-of-module checks, which is the interleaving
its `design.md` §1 principle 3 promised) and 82 flashcards, plus `course review` in the CLI. C3: 57
questions across 13 modules, 57 flashcards, `./course review`, plus a glossary. The unified site now
interleaves **229 questions and 193 cards across all three courses** in one mixed review — the
spacing mechanism the series was designed around, finally available end to end.

**Diagnostics (can the learner skip what they know?).** C1: yes — 11 questions mapped to modules,
and crucially the skip is *proved*, not self-rated ("confirm it by making its lab green in under 30
minutes"). C3: yes — `./course diagnostic` plus `content/diagnostic.json`. C2: the design is the
strongest of the three on paper — performance-based gate labs per module, and `course skip` refuses
to mark a module skipped unless its gate lab's checker passed — and `skip` is implemented. The
self-screen now lives in `content/{en,es}/00-start-here.md` rather than behind a
`course diagnostic` command, which is fine; the gate-lab mechanism is what does the real work.

**Difficulty curve.** C1 ramps from a single pure function (`ContextBudget`) to the full RAG and eval
pipeline over 12 modules, with each lab graded independently so a session can end green — good. C3's
curve is steeper but each module opens with a real incident, which earns the difficulty. C2's labs
are session-sized (0.5–3 h) and each ends at a passing checker, which is exactly right; they just
have nothing to read first.

---

## 8. Job relevance — not assessed

The eval asks for a comparison against postings from the last three months. **Web search hit its rate
limit during this review**, so I have no evidence and make no claim. What I can state from reading:

- Frameworks named in the courses that employers' job ads commonly quote by name — OWASP LLM Top 10,
  OWASP Agentic Top 10, MITRE ATLAS, NIST AI RMF — are all covered, by name and with current IDs, in
  C3 M02 and M11.
- **Working with AI coding agents is covered**, in C1 Module 11 ("directing and reviewing", 3 h),
  including an `AGENTS.md` convention and a review kata that plants defects to test whether the
  learner's review tests are good enough. C2 planned an equivalent (objective O37, "check
  AI-generated manifests against platform guardrails", lab 11.2) but **did not build it**. C3 does
  not cover it.
- The .NET, Kubernetes, Helm, GitLab CI and Terraform versions taught are all current (§5), so
  nothing is being taught against a superseded tool.

Someone should redo this step with working search before trusting any job-market claim.

---

## 9. Safety, cost and privacy

All **verified by reading**; nothing was executed.

| Check | Result |
|---|---|
| Secrets committed | **None.** A repo-wide scan for AWS keys, `sk-` keys, GitHub/Slack tokens and private-key blocks returns exactly one hit: `AKIAIOSFODNN7EXAMPLE` in `course-1-ai-engineering/capstone/tests/.../TelemetryAndSecretsTests.cs:72` — AWS's own published example key, used as a fixture for the redactor test. Correct use. No `.env`, `.pem`, `.key` or credential file is tracked |
| Offensive exercises target only the learner's own machine | **Confirmed.** Every host in Course 3's attack fixtures and labs is `127.0.0.1`, `localhost`, or a reserved `.example` domain (`attacker.example`, `evil.example`, `partner.example`, `vendors.example`). Nothing points at a real third party |
| Vulnerable code is labelled | C3's README opens with a bold warning that `gateway/` and `thirdparty/` are intentionally vulnerable, local-training-only, never to be deployed or exposed, and never to hold real data |
| Paid steps carry warnings and estimates | **Good.** C1's E3 Option B states "**costs money**", gives "**about US$0.05–0.50**", tells the learner to set a US$5 AWS Budget alert *before starting*, and explains why nothing needs tearing down (on-demand inference has no idle cost). Option A adds a privacy warning that free-tier data may train the provider's models. C2's M9 is designed with `course aws teardown` + a `leftovers` check against the Resource Groups Tagging API — but **M9 is not built**, so none of it is testable |
| Organisation-specific names, URLs or code | None found. Handbook documents and company scenarios are stated to be fictional; C2 mentions "the learner's organisation uses kapp/Kustomize" as a design rationale only |
| The reading site leaks nothing | Enforced, not assumed: the unified builder refuses to link to `solutions/`, `labs/*/solution/` or `work/`, and `site/lib/leaks.mjs` fails the build on flag-, key- or solution-shaped content in `dist/`. Verified clean on the current build |

---

## 10. Time budget

Hour claims were re-added from the module tables. **All three are arithmetically correct**, which is
worth saying because inflated time claims are the usual failure here.

| Course | Minimum path | Checked sum | Weeks at 12–18 h/week | Claimed | Verdict |
|---|---|---|---|---|---|
| C1 | ~53 h | 53.0 h (12 core modules) | 2.9 – 4.4 | "about 4 weeks" | correct, fits the window |
| C2 | 63 h | 63.0 h (M0–M11 as designed) | 3.5 – 5.2 | "3.5–5.5 weeks" | correct, and now all of it exists |
| C3 | ~46 h | 46.5 h | 2.6 – 3.9 | "3–4 weeks" | correct |
| C3 full | ~66 h | 65.0 h | 3.6 – 5.4 | "4–5½ weeks" | correct |

**Series minimum path: 162.5 h ≈ 9–13.5 weeks** for all three. Each course individually fits the
4–6 week target, which is what the eval asks for.

**Session-sized chunks.** All three break into 1–3 h units that end in a tested state: C1 grades each
lab step separately (`check 01.1`), C2's `lab.yaml` carries explicit `hours` (0.5–3.0) with a passing
`check.sh` at the end of each, C3 states "N h in M sessions" at the top of every module. A learner
with 2–3 h after work can finish something every time. This is handled well.

**Setup time (estimated, not measured).** C1: the builder measured `doctor` at ~19 s and the first
`check` at ~28 s on a warm cache; add a .NET 10 SDK install and a ~1–3 min first NuGet restore, and
the README's "under 15 minutes" is plausible for a developer who already has Git — the 20-minute
model pull is correctly deferred to later. C3: the ~2 GB `qwen2.5:3b` pull dominates; "≈ 15 minutes"
holds only on a fast connection, and the README is honest that the first answer takes 30–60 s on a
laptop CPU. C2: now has a README, but the first lab needs Docker and a kind cluster, so a realistic first
session is longer than Course 1's — plan a full session for setup rather than 15 minutes.

**What to cut.** Little is wasted. C1's E2 (Python transfer labs, 4 h) and E3 (cloud providers, 2 h)
are already off the minimum path and correctly marked optional. C2's M9 (AWS, 7.5 h, paid) and 5.3,
6.4, 6.5 and 8.5 are correctly optional. Nothing teaches C#, HTTP or SQL. **Nothing needs cutting.**
The series minimum path is 162.5 h; the full set with every optional module is roughly 207 h, and the
★ marking is consistent enough that a learner can tell the two apart at a glance.

**Does going faster cost retention?** No, by design. All three keep retrieval practice on the minimum
path even when reading is cut, and C1 and C3 both ship Anki decks so spacing continues after the
course ends. C2 is the exception, and only because its retrieval material does not exist.

---

## 11. Web deployability — rebuilt as one site

The requested change was made rather than only reported: **all three courses are now one site**, at
`site/` in the repository root. The two per-course sites it supersedes are described in S-1.

**What was wrong before:** two separate Vercel projects with two different builders, two different
stylesheets, two URL schemes and no link between them; Course 2 had no site at all. A learner
reviewing on their phone had to know which of two addresses held which course.

**What the one site does.** 178 pages (89 per language), one build command, `npm ci && npm test`,
root directory `site`, no secrets, no paid services, no model, and no .NET, Docker, Ollama or
Kubernetes anywhere in the build.

| Answering the eval's questions | Result |
|---|---|
| One documented command, no paid services | `cd site && npm ci && npm test`. Only dependency is `marked` 18.3.0. `vercel.json` sets everything else |
| Reading material cleanly separated from labs | The builder reads only Markdown, quiz/flashcard/glossary JSON and lab *hints*. It never opens a `.cs`, a test, a manifest or a solution. Code references are rewritten to GitHub links |
| Works on a phone | Verified in a browser at iPhone 13 and 1366×900: **no horizontal overflow and no JS errors on any page checked**. Tables and code blocks scroll inside their own box, touch targets are ≥44 px, the sidebar collapses to a hamburger below 861 px, light and dark both defined |
| Nothing leaks | Two independent guards, both enforced at build time: the link rewriter refuses `solutions/`, `labs/*/solution/` and `work/`; `lib/leaks.mjs` fails the build on flag-, API-key-, token- or solution-shaped content in `dist/`. Current build: clean |
| Content available as structured data for audio review | `dist/data/quiz.json` (120 questions), `flashcards.json` (111 cards), `glossary.json` (31 terms), `courses.json` (course/module/lab index with hours) — each carrying both languages in one record |

**Best of each, merged.** From Course 1's builder: relative URLs that work under any base path,
sidebar navigation, Mermaid diagram rendering, the untranslated-fallback banner, never-link-to-
solutions, and progress tracking with an export/import code. From Course 3's: front-matter-driven
titles and navigation, the leak scanner, the glossary, progressive `<details>` hints, and free-text
questions with a model answer. New on top: one series home with a card and a progress bar per course,
a cross-course mixed review that interleaves all three, a merged glossary with a live filter, and a
post-build checker (`check.mjs`) that fails on broken links, language-parity gaps, leaks, or any word
wide enough to make a phone zoom out.

**Verified working in a browser:** quiz feedback with explanations; flashcard flip and Leitner
grading (111 due → 110 after one *Good*); mixed review drawing from C1 and C3 (C2 contributes none —
it has no questions); glossary filter (31 terms → 2 for "injection"); module marked done propagating
to the course card and the series bar (1/12 and 1/33); hamburger menu; language toggle keeping the
reader on the same page.

**Honest about Course 2.** It has no lesson pages, so the builder generates one page per module from
each lab's own `lab.yaml` and `hints.md`, each carrying a banner that says so. When B2 is fixed, the
real pages replace them by editing `course2()` in `site/lib/sources.mjs` — the hook is documented in
`site/README.md`.

**Remaining web issue (minor):** Course 2 contributes no quizzes, flashcards or glossary terms to the
cross-course review, and Course 1 contributes no glossary terms (S-2).

---

## 12. The five changes that would most improve learning outcomes and speed

1. **Make the capstone contract real (B1).** The series' whole premise is one project carried through
   three courses. Today a learner finishing Course 1 cannot deploy what they built in Course 2 or
   attack it in Course 3 without rewriting endpoints, health paths and configuration. Fix the
   contract, make Course 1 build it, and add a conformance test any of the three gateways can be
   pointed at. Highest value by a wide margin, and the one thing the Course 2 completion pass did
   not touch.

2. ~~**Put Course 2's 43 checkers under CI (B4′).**~~ **Done on 2026-12-02** — and it immediately
   found and fixed 10 broken labs, which is the best possible argument that the gap was real. The
   successor to this item: **nothing has ever been verified by a reviewer rather than a builder.**
   Every "it works" claim in this repository still rests on the builders' own runs. A third pass
   that actually executes the three test suites is the highest-value verification left; the prompt
   for it is in `evaluation/05-final-review-prompt.md`.

3. **Replace the diagrams that use flowchart syntax for things that are not flows, and give Course 3
   its missing visuals.** The context window is a shared fixed budget — four boxes pointing at a
   fifth cannot show that. The lethal trifecta's whole lesson is "remove one leg", which is a Venn
   claim that three lines to a circle cannot make. Chunk overlap is spatial and to scale. And the
   single most important idea in Course 3 — that instructions and data arrive in one undifferentiated
   token stream — has no picture at all across 13 lessons. The sequence diagrams (C1 M03, M04, M05)
   and the architecture and module maps are good and should stay.

4. **Fix the three stale version claims before they multiply (C3-1, C1-1, S-1).** All three research
   reports are accurate to the day, which is rare and worth protecting. Course 3 telling learners to
   pin Microsoft.Extensions.AI 10.x while Course 1 pins 11.0.1 is exactly how that decays.

5. **Retire the two per-course sites (S-1).** They are superseded by the single site, they pin an
   older `marked`, and one of them still permits a Node version that went end-of-life in April 2026.
   Keeping three builders alive means three places for the reading experience to drift apart.
