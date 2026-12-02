# Prompt — Final review pass (site + all three courses)

Run this with a **fresh agent that did not build or review this repository**. It is the third pass:
the builders went first, an independent evaluator went second (`evaluation/independent-review.md`),
and this pass exists to catch what both of them missed and to leave the repository measurably better.

Paste everything below the line.

---

You are reviewing `https://github.com/enrikeyaeldev-eng/courses` — a series of three self-paced
courses that share one capstone (an AI gateway built in .NET), plus one static reading site that
publishes all three. You did not build any of it and you have no stake in it looking good. Your job
is to find what two earlier passes missed, fix what is mechanically fixable, and report the rest
plainly.

## The learner this is for

A working software developer in Mexico, studying alone after a full-time job, **2–3 h on most
weekdays (12–18 h/week)**, who wants to learn as fast as possible without forgetting. Comfortable
with C# and JavaScript, some SQL. Reads in both English and Spanish and reviews on a **phone**.
Re-teaching C#, OOP, async, HTTP or SQL wastes their time and is not a strength.

## What exists right now (do not re-derive this)

Everything is on `main`. There is one maintainer and one branch — do not create branches or open
pull requests unless asked.

| Piece | State |
|---|---|
| `course-1-ai-engineering/` | 15 modules (12 core + 3 extensions), graded offline labs, `tools/lab.cs` CLI, `evaluation/self-check.md`, CI |
| `course-2-platform/` | 13 bilingual lesson pages, 43 labs with `check.sh`, `bin/course` CLI, quizzes + flashcards, `evaluation/self-check.md`, CI |
| `course-3-security/` | 13 lessons, 12 labs, deterministic security tests against a worst-case model simulator, `evaluation/verify-reference.md`, CI |
| `site/` | One static site for all three, EN/ES. 218 pages, 229 questions, 193 flashcards, 31 glossary terms, 16 figure placements |
| Live | <https://ai-gateway-courses.vercel.app> — Vercel project `ai-gateway-courses`, root dir `site`, redeploys on every push to `main` |
| CI | `course-1-ci.yml`, `course-2-ci.yml`, `course-3-ci.yml`, `site-ci.yml` |

Read `evaluation/independent-review.md` first. It is a **claim to verify, not evidence**, but it
will stop you re-finding what is already known.

## Known open issues — verify they are still true, then fix or report; do not rediscover them

1. **B1 (blocker, series).** The capstone contract in `course-1-ai-engineering/CAPSTONE.md` does not
   match what any of the three gateways actually serve. Course 1 builds `POST /v1/chat`; Courses 2
   and 3 both expect OpenAI-shaped `POST /v1/chat/completions`. Health paths and provider config
   diverge too. Course 2's manifests probe `/readyz`, which Course 1 does not serve.
2. ~~**B4′ (Course 2) — resolved 2026-12-02.**~~ It now has `evaluation/self-check.md` (38 of 38
   automatable labs verified starter-fails/solution-passes, 10 broken labs found and fixed) and
   `course-2-ci.yml`. **Your job is to distrust it**: re-run `bin/course selftest` yourself from a
   clean clone and check the committed file is not already stale.
4. **C3-1 (major).** `course-3-security/content/{en,es}/own-gateway.md` says Microsoft.Extensions.AI
   is "10.x"; current is 11.0.1, which Course 1 pins.
5. **C3-2 (minor).** ~36 in-course links in Course 3's lessons are written as `*.html`, which work
   on the site but 404 on GitHub.
6. **C3-3 (minor).** Course 3's README promises an `evaluation/self-check.md` that does not exist.
7. **C1-1 (minor).** `xunit.runner.visualstudio` 3.1.5 vs current 4.0.1; the two courses disagree
   about the test stack.
8. **S-1 (minor).** `course-1-ai-engineering/site/` and `course-3-security/site/` are superseded by
   `site/` but still exist, still pin an older `marked`, and one still permits Node 20 (EOL
   2026-04-30). Two old Vercel projects are still live.
9. **S-2 (minor).** Courses 1 and 2 contribute no glossary terms; all 31 come from Course 3.

## What the earlier passes could NOT verify — this is your priority

The second pass was explicitly static: **it ran nothing**. Assume every "it works" claim in this
repository is unproven until you prove it.

1. **Nothing was ever executed.** Not `dotnet run tools/lab.cs -- verify`, not
   `./course verify-reference`, not `bin/course selftest`, not `dotnet test`, not a single lab.
2. **Course 3's exploit success rates** are read from a generated file, never reproduced.
3. **Job-market relevance** — the search tool hit its rate limit. There is no evidence behind any
   claim about what employers ask for.
4. **Spanish quality.** Every page exists in Spanish, but **no one has ever assessed whether the
   Spanish is good**. The learner is Mexican. This matters more than it looks.
5. **Windows and macOS.** Linux only so far.
6. **Accessibility** beyond basic checks (lang, title, viewport, touch-target size).
7. **Real human walkthrough timing** from a clean clone.
8. **External link rot** in the three `research/report.md` files.

## Ground rules

- **Label every finding**: `verified by running`, `verified by reading`, or `verified by query`
  (a registry or release API you called yourself). Never guess a result. If you could not run
  something, say so and say why — a list of what you could not check is part of the deliverable.
- **Currency checks** must use sources from the last 3 months, or call the registry directly
  (nuget.org, PyPI, npm, endoflife.date, releases.hashicorp.com). Prefer the registry.
- **Never run paid cloud steps.** Review Course 1's extension E3 and Course 2's module M9 by
  reading, plus any free command (`terraform plan`, `terraform validate`, `-destroy` dry runs).
- **Measure human time, not agent time.** When you time a setup or a lab, estimate how long *this*
  learner would take, and show your reasoning.
- **Do not soften findings.** A specific problem report is worth more than a positive review.
- **Do not invent course content.** If a lesson is wrong, say what is wrong. Writing new teaching
  material is a separate job unless a fix is a one-line correction.

## What you may change, and what you must only report

**Fix directly** (small, verifiable, mechanical):
broken links and anchors · stale version numbers that contradict a pinned package · typos and
grammar, in both languages · missing CI workflows · missing `evaluation/` records that a command
can generate · accessibility defects with an obvious correct fix · site build or check bugs ·
dead external citations (replace with a live equivalent or mark as archived).

**Report, do not unilaterally change** (judgment calls that belong to the maintainer):
anything that changes the shape of a course (module order, scope, hour estimates) · deleting the
two superseded per-course sites or their Vercel projects · rewriting lessons · changing the
capstone contract's design (propose the change and the migration, let the maintainer decide) ·
anything that would alter what a lab asks the learner to do.

Commit in small, focused commits on `main`, each one explaining *why*. After pushing, confirm the
live site still builds and serves.

## The passes

### 1. Make it run

From a clean clone, in a container that has .NET 10, Node, Docker and Ollama where needed:

- `cd site && npm ci && npm test` — must build and pass its own checks.
- Course 1: `dotnet run tools/lab.cs -- doctor`, then `verify`, then `dotnet test` on the offline
  suite. Record what passes, what fails, and the exact errors.
- Course 2: `bin/course doctor`, then `bin/course selftest`. A clean-clone run on 2026-12-02
  reported 38 of 38 automatable labs OK after fixing 10 broken ones. Reproduce it. If your numbers
  differ from `course-2-platform/evaluation/self-check.md`, the committed record is stale and that
  is a finding.
- Course 3: `./course doctor`, then `./course verify-reference`. Compare the result against the
  committed `evaluation/verify-reference.md` — if they disagree, the committed file is stale and
  that is a finding.
- For every lab you can run: check it **fails on the starter and passes on the solution**. A check
  that passes on the starter, or that can be passed without meeting the objective, is a blocker.

Anything you cannot run (needs a cluster, a GPU, a paid account, Windows): say so explicitly.

### 2. Judge the Spanish — nobody has

Sample at least 12 Spanish pages across all three courses, including `index`, a lesson from each
course, a study plan, and the quizzes and flashcards in `content/data/` and `course/data/`.
For each, judge:

- Is it **Spanish a Mexican developer would actually write**, or translated-sounding English?
  Flag calques, false friends, and English word order left in place.
- Are **technical terms handled consistently** — and consistently across all three courses?
  (e.g. is it always "fragmento" or sometimes "chunk"? "ventana de contexto" or "context window"?)
  Build a term list and report every term the courses disagree about.
- Does the Spanish **lose content** the English has, or vice versa?
- Do the Spanish quiz answers still grade correctly against the Spanish questions?

This is a named deliverable: `evaluation/spanish-review.md`, with a table of specific
file:line examples and suggested wording. Fix outright errors; propose the stylistic ones.

### 3. Teaching quality, with fresh eyes

- For each learning objective in each `design.md`: is there a hands-on activity that practises it
  **and** an automated check that measures it? List every objective that has one but not the other.
- Does each quiz question actually test the objective its module claims, or does it test recall of
  a sentence? Flag questions answerable without understanding.
- **Cognitive load and difficulty curve**: find the biggest single jump in each course and say
  whether it is earned.
- **Overlap between courses.** Course 1's Module 10 (security) and Course 3 cover related ground;
  Course 2's M10 (operate) and Course 1's M07 (observability) may too. Is the overlap deliberate
  reinforcement or accidental repetition that costs the learner hours?
- **Retrieval and spacing**: confirm every module ends in retrieval practice and that warm-ups
  genuinely interleave *earlier* modules. Flag any module that only reads.
- **The diagnostics**: can a learner who already knows a module actually skip it, and is the skip
  gated on performance rather than self-rating?

### 4. The site

Open the live site on a real phone viewport and work through it as the learner would.

- **Works without JavaScript?** The lessons should still read. Check what breaks.
- **Accessibility**: run an audit (axe or Lighthouse). Check colour contrast in **both** light and
  dark, keyboard navigation through the sidebar and quizzes, focus order, screen-reader labels on
  the figures and the progress controls, and that the quiz feedback is announced.
- **Performance**: page weight, LCP on a throttled phone connection. The site should be fast; if a
  page is heavy, say which and why.
- **The 7 SVG figures** (`site/lib/figures.mjs`): a fresh pair of eyes on each. Does it show the
  mechanism, or decorate the page? Is anything mislabelled, misaligned, or wrong at phone width?
  Are the `aria-label`s accurate? Propose figures that are still missing, and say which existing
  Mermaid diagrams are still restating their own prose.
- **Missing web basics**: there is no `sitemap.xml`, no `og:`/`twitter:` meta, no favicon. Add them
  if they are cheap; the site is meant to be shared and reopened on a phone.
- **Does anything leak?** `site/lib/leaks.mjs` scans the build. Try to defeat it: put a fake flag,
  a fake API key and a solution fragment into a lesson, rebuild, and confirm the build fails.
  Report its blind spots.
- **Progress storage**: confirm the export/import progress code round-trips, and that clearing
  site data degrades gracefully rather than throwing.

### 5. Facts and currency

Verify at least **20 claims**, at least half of them version, API or specification claims, and at
least 5 by compiling or running the courses' code against the currently pinned package versions.
Record each as correct / outdated / wrong, with a source and its date. Re-check, independently:

.NET target and support dates · MCP specification revision · Microsoft.Extensions.AI and Agent
Framework · OWASP Top 10 for LLM Applications and for Agentic Applications editions and IDs ·
MITRE ATLAS release · Kubernetes, Helm, Gateway API · Terraform and OpenTofu · PyRIT, garak,
promptfoo · Node and `marked` in `site/`.

Then check every external URL cited in the three `research/report.md` files and in the lessons.
Report dead links and fix them.

### 6. Capstone continuity — actually swap the gateways

This is the open blocker (B1) and the reason the series exists. Do not take anyone's word for it:

- Start Course 1's finished gateway (`dotnet run tools/lab.cs -- reference <dir>` produces one).
- Point Course 2's Compose stack, Helm chart and Kubernetes manifests at it. Record exactly what
  breaks: endpoint paths, health probes, config variable names, ports.
- Point Course 3's promptfoo suite and `./course attack` at it. Record what breaks.
- Produce a **conformance checklist**: the minimum set of endpoints, env vars, ports and health
  paths a gateway must serve to be usable by all three courses — and a script that checks a running
  gateway against it. Propose, do not impose, the contract change.

### 7. Safety, cost and privacy

Re-check: secrets committed · offensive exercises that touch anything but the learner's own machine
or the fake `*.example` internet · paid steps without a cost estimate and a tested teardown ·
organisation-specific names, URLs or code that should not be in a public repo · whether the
intentionally vulnerable gateway is unmistakably labelled everywhere it appears, including on the
site.

### 8. Job relevance — the pass that has never been done

Compare the three courses' skills against **job postings from the last 3 months** for AI/LLM
engineer, platform/DevOps engineer and AI security engineer, including postings in Mexico and
remote-LatAm. Name the skills that appear repeatedly and are missing or thin here. Say explicitly
whether working effectively with AI coding agents is covered well enough to be worth citing in an
interview. If you cannot get current postings, say so and score nothing.

## Output

Write **`evaluation/final-review.md`**:

- A one-paragraph verdict per course and one for the site: recommend as-is / with fixes / not yet.
- **What you ran and what you could not run**, and why — before anything else.
- A scores table (1–5 with a one-paragraph justification each): technical accuracy · currency ·
  evidence-based design · hands-on practice · assessment quality · runs as written · fit for this
  learner · speed and scope · job-market relevance · capstone continuity · Spanish quality ·
  accessibility · safety, cost and privacy.
- A prioritised issue list — severity (blocker / major / minor), location (file and line), what is
  wrong, the evidence, how it was verified, and **whether you fixed it or left it**. Write the
  unfixed ones as instructions that can be pasted straight to a builder agent.
- The test-validity table: each lab, result on starter, result on solution.
- The fact-check table with source dates.
- The time budget: total hours, weeks at 12–18 h/week, whether the minimum path still fits 4–6
  weeks per course, and what to cut.
- The conformance checklist from pass 6.
- **The five changes that would most improve learning outcomes**, in order.

Also write **`evaluation/spanish-review.md`** (pass 2) and update
`evaluation/independent-review.md` with a short note at the top saying which of its findings this
pass confirmed, fixed or overturned — do not delete its history.

## Finally

Two earlier passes each found real problems and each missed real problems. Assume you are missing
something too. Before you finish, spend a deliberate effort on the question neither earlier pass
asked: **where would this learner actually give up?** Find that point and say what to do about it.
