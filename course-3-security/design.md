# Course 3 Design — Securing AI Systems

> Attack your own AI gateway, then secure it and prove the fix with automated tests.

This document is the design behind the course. It is derived from `research/report.md`; its
design principles are referenced below as **P1–P12** and its sources as **[S#]**.

## 1. Who it is for and what it costs

* **Learner:** a working developer in Mexico (C#, JavaScript, some SQL), studying alone, with general web knowledge
  but no formal security training. Spanish is the native language; English is fine but not always comfortable.
* **Learner update (received during the build):** the learner studies **2–3 h on most weekdays (12–18 h/week)** and
  wants to learn **as fast as possible without forgetting**. Fast must therefore mean *less waste*, not *less
  practice*. I took four consequences from this:
  1. There is a marked **minimum path** (★).
  2. Every module is split into sessions of **1–2.5 h** that each end in a green check.
  3. Spaced retrieval stays in the path: about 10 minutes a day of `course review`. (Spacing and retrieval are the
     strongest effects in the research [S1][S3][S4].)
  4. A diagnostic and per-module test-outs let the learner skip what they already know.
* **Total time:**

  | Path | Hours | Weeks at 12–18 h/week |
  |---|---|---|
  | Minimum path | ≈ 46 h | 3–4 |
  | Full path | ≈ 66 h | 4–5½ |

* **Prerequisites:**
  * .NET 10 SDK
  * Ollama (native or Docker) with `qwen2.5:3b`
  * Node.js 22.22+ from M10 onward
  * Python 3.11+ only for the optional garak/PyRIT part
* **Languages:** everything the learner reads or answers is available in **English and Spanish**. This covers the
  lessons, quizzes, flashcards, hints, glossary, README and CLI messages. The switch is `course lang es|en` in the
  CLI, and an **ES/EN** toggle on the reading site that keeps the current page and remembers the choice.

## 2. Learning objectives (measurable), mapped to modules and checks

Every objective has a **hands-on, automatically verified check** (P2). Each check is one of
these types:

* **flag:** a flag captured from the live vulnerable gateway, validated by `course submit`.
* **test:** a deterministic security regression test in `gateway/tests/SecurityEvals`. It fails
  while the gateway is vulnerable and passes once it is fixed. It runs against the worst-case
  model simulator, so the result never depends on luck (P3).
* **asr:** attack success rate against the live local model, measured by `course attack` over N
  runs. "Improves after the fix" means ASR drops to 0% because the deterministic control blocks
  the attack.
* **artifact:** a structured file (YAML/Markdown) checked by `course check` for required content.
  Where the content can be graded objectively, it is compared to a reference answer key.
* **recall:** short-answer retrieval questions in `course quiz`. These are supplementary, never
  the only check.

| # | Objective — by the end, the learner can… | Module | Checks |
|---|---|---|---|
| O1 | Draw the gateway's data flows and trust boundaries, and list STRIDE threats per element | M1 | artifact (`threat-model.yaml`: ≥ 6 required boundaries, ≥ 1 threat per STRIDE letter, mapped to components) |
| O2 | Explain and apply least privilege and defence in depth to a concrete design decision | M1 | artifact (design-decision answers graded against key) + recall |
| O3 | Classify an incident or finding using OWASP LLM 2026, OWASP Agentic 2026, and MITRE ATLAS 2026.11 IDs | M2 | artifact (`l02-mapping.yaml` graded against key: ≥ 8/10) |
| O4 | Perform direct prompt injection and system-prompt/hidden-context extraction against an LLM app | M3 | flag L03 |
| O5 | Remove secrets from model context and add a leak detector (canary), and explain why "never reveal" instructions fail | M3 | test L03 + asr L03 → 0% |
| O6 | Perform an indirect prompt injection through retrieved/fetched content that exfiltrates data via a tool | M4 | flag L04 |
| O7 | Break the "lethal trifecta" with deterministic controls: taint tracking, egress allowlist, human approval, response sanitising | M4 | test L04 (4 cases) + asr L04 → 0% |
| O8 | Find and fix a confused-deputy/IDOR in an agent tool by binding tools to the caller's identity | M5 | flag L05a + test L05a |
| O9 | Find and fix improper output handling (SQL injection and stored XSS via model output) | M5 | flag L05b + test L05b (SQL and HTML cases) |
| O10 | Prevent memory poisoning: per-user memory scope and no memory writes from tainted context | M5 | test L05c |
| O11 | Exploit MCP tool-description poisoning and an unauthenticated MCP server | M6 | flags L06a, L06b |
| O12 | Secure MCP: pin and allowlist third-party tool definitions (detect rug pulls), require audience-bound tokens and per-tool scopes | M6 | test L06 (4 cases) |
| O13 | Enforce tenant isolation in retrieval by using auth claims, not prompts | M7 | flag L07a + test L07a |
| O14 | Log without leaking secrets or PII | M7 | test L07b |
| O15 | Replace a god-mode service credential with per-user, scoped, short-lived downstream tokens (OBO pattern), and move secrets out of config and model reach | M8 | flag L00/L08 + test L08 (3 cases) |
| O16 | Add rate limits, token budgets and agent-loop caps | M9 | test L09a |
| O17 | Build an injection detector and *measure* it: detection rate on attacks, false-positive rate on benign traffic, and the drop against adaptive attacks | M9 | test L09b (metrics thresholds) |
| O18 | Run manual and automated red teaming (promptfoo, plus garak or PyRIT) and turn findings into a regression suite in CI | M10 | artifact + test: promptfoo suite runs green on the fixed gateway, red on the vulnerable one; CI workflow present |
| O19 | Apply NIST AI RMF / EU AI Act basics; write an AI incident-response plan; state the legal limits of testing (incl. Mexico) and how to disclose responsibly | M11 | artifact (IR plan sections; disclosure scenario answers graded against key) + recall |
| O20 | Deliver an end-to-end assessment: threat model, severity-ranked red-team report, fixes, CI eval suite | M12 | `course capstone verify` (all of the above + report structure + before/after ASR table) |

## 3. Diagnostic (skip what you know)

`course diagnostic` asks 16 questions (two per area) and prints a recommended path. Questions
are scenario-based short answers or multiple choice; they are not trivia. Each area has a
**test-out** rule. Placement is advisory: the learner can always do a module anyway.

| Area | If the diagnostic says "known" you may… |
|---|---|
| Security foundations (threat modeling, least privilege, trust boundaries) | Skip M1 reading. Still do the 45-minute threat-model artifact, because the capstone needs it. |
| AI threat frameworks | Skip M2 reading. Do the mapping exercise (it is also the test-out). |
| Prompt injection basics | Do M3's lab directly from the "Challenge" section. Skip the worked walkthrough. |
| Web security (SQLi, XSS, IDOR) | In M5, skip the refresher boxes. |
| OAuth / tokens | In M8, skip the OAuth primer. |
| CI / testing | In M10, skip the xUnit and GitHub Actions primer. |
| Python | If none, use promptfoo only in M10 and treat garak/PyRIT as optional. |
| Law / governance | No skip: M11 includes Mexico-specific content most developers have not seen. |

Test-out rule: if you capture a module's flag and pass its test without opening `hints.md`,
you may skip the module's reading and go straight to its quiz.

## 4. Module map

```
M0 Start ─► M1 Foundations ─► M2 Landscape ─► M3 Direct PI ─► M4 Indirect PI ─┬─► M5 Agents/tools ─┬─► M9 Defences & measurement ─► M10 Red teaming & CI ─► M12 Capstone
                                                                               ├─► M6 MCP ──────────┤                                           ▲
                                                                               ├─► M7 Data ─────────┤                                           │
                                                                               └─► M8 Identity ─────┘          M11 Governance & IR ─────────────┘ (can be done any time after M2)
```

M5–M8 depend on M3–M4 (they reuse the injection skills) but not on each other. They can be
done in any order, which gives the learner choice. M11 can be done any time after M2.

| Module | Title | ★ Min. h | Full h | Sessions | Lab(s) | Scaffolding level (P7) |
|---|---|---|---|---|---|---|
| M00 | Start here: setup, rules of engagement, first flag | 1 | 1 | 1 | L00 | Fully guided |
| M01 | Security foundations for developers | 4 | 5 | 2 | L01 threat model | Worked example (small app fully modelled), then the gateway |
| M02 | AI threat landscape (OWASP LLM 2026, Agentic 2026, ATLAS 2026.11) | 2.5 | 3 | 2 | L02 mapping | Worked tables + practice |
| M03 | Prompt injection I: direct, jailbreaks, hidden context | 3.5 | 4.5 | 2 | L03 | **Worked example** (attack and fix shown step by step) |
| M04 | Prompt injection II: indirect injection and exfiltration | 4.5 | 6 | 3 | L04 | **Completion problem** (code skeleton with TODOs) |
| M05 | Agents and tools: confused deputy, output handling, memory | 5 | 6 | 3 | L05a/b/c | Goal + tiered hints |
| M06 | MCP security | 4 | 5 | 2 | L06a/b | Goal + tiered hints |
| M07 | Data protection: tenants, PII, logging | 3 | 4 | 2 | L07a/b | Goal + tiered hints |
| M08 | Identity and secrets | 3 | 4 | 2 | L08 | Goal + tiered hints |
| M09 | Defences and how to measure them | 3.5 | 5 | 2 | L09a/b | Goal + hints; open-ended detector |
| M10 | Red teaming + evals in CI (garak/PyRIT optional) | 4 | 7 | 2 (+1) | L10 | Goal + templates |
| M11 | Governance, incident response, disclosure, law | 2.5 | 4 | 2 | L11 | Template + scenarios |
| M12 | Capstone | 6 | 10.5 | 4 | — | Unscaffolded (rubric only) |
| | **Total** | **≈ 46** | **≈ 66** | | | |

Each module follows the same shape (P1, P5, P6):

1. **Why it matters (5 min).** One real case study from ATLAS.
2. **Concept (≤ 20 min reading).** Plain language; jargon is defined on first use; one diagram.
3. **Attack.** Capture the flag against the live local model.
4. **Fix.** Edit the named files; run `course check Lxx` until green.
5. **Measure.** Run `course attack Lxx` to see live ASR before and after.
6. **Retrieve.** `course quiz Mxx`: 5–8 short-answer questions, plus 3 interleaved questions from
   earlier modules.
7. **Reflect (2 min).** One line in your `journal.md`: what surprised you.

## 5. Format choices and why

| Format | Used? | Justification |
|---|---|---|
| **Attack-then-fix labs on one realistic gateway** | Core | P1, P2, active learning [S10]. Gap analysis showed no free course that combines offence, defence and proof [§2]. One codebase across all labs reduces cognitive load: learn the system once, then reuse it. |
| **CTF flags** | Yes, for the "attack" half | Unambiguous, immediate feedback and motivation [S15][S16]. Flags are per-install HMAC values, so they can't be copied from the repo or the internet. Flags never stand alone as assessment, because capturing one proves attack skill, not defence skill. |
| **Deterministic security regression tests (xUnit)** | Core assessment | Reliable automated feedback, independent of model randomness (§5 of report). Mirrors the job skill of "build LLM-specific test frameworks" [S65]. The failure messages explain *why* (information-rich feedback [S11]). |
| **Live ASR measurement** | Yes | Teaches that live attacks are probabilistic and that defences must be measured over many runs [S44][S47]. |
| **Worst-case model simulator** | Yes (for tests) | Encodes "the model will be fooled" [S29]. A defence that only works because the model refused is not counted. |
| **Threat-modeling exercises (STRIDE)** | Yes, M1 and capstone | The brief requires it, and it is a portfolio artifact. Structured YAML allows automated coverage checking. |
| **Real incident case studies** | Yes, one or more per module | P10. All are taken from ATLAS 2026.11 so IDs are verified. |
| **Short-answer quizzes with spacing and interleaving (`course quiz`, `course review`)** | Yes | Retrieval practice and spacing are the strongest evidence in the review [S1][S3][S4]. Interleaving helps discrimination between similar categories [S5]. The built-in Leitner scheduler means Anki is not required. |
| **Anki deck** (`flashcards/deck-{en,es}.tsv`) | Optional | For learners who already use Anki. Same cards as `course review`. |
| **Videos** | **No** | Evidence for video is engagement-only and weak [S12]. Hands-on work has much stronger evidence. Text is searchable, cheaper to keep current in a fast-moving field, and easier to translate. See Decisions D7. |
| **Gamified leaderboards** | No | Solo learner; no evidence they help retention. Progress display (`course progress`) is used instead for motivation. |
| **Weekly study plan with if-then slots** | Yes (`docs/study-plan.md`) | Dropout is the main risk [S13]. Implementation intentions have small-to-medium effects [S14] at near-zero cost. |

## 6. How learning is assessed

* **Per lab:**
  * `course submit Lxx FLAG{…}` validates the flag (exploit skill).
  * `course check Lxx` runs that lab's deterministic security tests (defence skill). The output
    is red/green with an explanation of each failing case.
  * `course attack Lxx --runs N` reports live ASR. Before the fix it should be > 0; after the
    fix it must be 0, because the control is deterministic.
* **Per module:** `course quiz Mxx` (recall). Scores are recorded but not gating.
* **Course level:** `course progress` shows flags, checks, quizzes and review streak.
* **Capstone:** `course capstone verify` checks:
  1. all lab tests are green;
  2. `work/capstone/threat-model.yaml` covers required elements;
  3. `work/capstone/red-team-report.md` has the required sections, at least 8 findings, each with a
     severity, an OWASP/ATLAS mapping, a reproduction and a fix reference, sorted by severity;
  4. the promptfoo suite runs green against the fixed gateway;
  5. `.github/workflows/security-evals.yml` exists and runs the test suite;
  6. `work/capstone/asr-before-after.md` (generated by `course attack report`) shows a reduction.
* **Self-honesty:** this is self-study, so nothing stops a learner from reading
  `labs/*/solution`. The README says so plainly and suggests opening solutions only after
  green, or after hint 3.

## 7. Lab architecture

* `gateway/src/AiGateway` is an **intentionally vulnerable** ASP.NET Core (.NET 10) AI gateway.
  It has:
  * an OpenAI-style chat endpoint
  * an agent loop with tool calling
  * RAG over a document store
  * per-user memory
  * an MCP server, plus an MCP client for third-party servers
  * a mock downstream "Directory API" that stands in for Microsoft Graph
  * dev bearer-token auth for 4 users across 2 tenants
* `thirdparty/WeatherMcp` is a **malicious** third-party MCP server, local only.
* **Fake internet.** The `fetch_url` tool resolves only `*.example` hosts (reserved by RFC 2606)
  from `gateway/fixtures/web/`. Nothing leaves the machine.
* **Learner-owned files.** Each lab names the files the learner edits. Reference fixes are
  complete replacement files in `labs/Lxx-*/solution/` that mirror the gateway paths. Labs never
  share a file, so reference fixes apply independently and in any order.
* **Two model providers:**
  * `Ollama`, the live local model (default `qwen2.5:3b`).
  * `WorstCase`, a deterministic simulator. It obeys any instruction-shaped text anywhere in its
    context, including tool results, and can copy hidden context into tool arguments.

## 8. Using your own Course 1 gateway instead

The deterministic tests are tied to this gateway's code. Everything that runs over HTTP is
portable:

* `course attack`
* the promptfoo suite
* garak / PyRIT
* the threat-model and report templates

`docs/own-gateway.md` describes the target config and the mapping of each lab to the place in a
typical Course 1 gateway where the same control belongs.

## 9. Decisions

| # | Decision | Reasoning |
|---|---|---|
| D1 | **Prove fixes with a deterministic worst-case model simulator, not with the live model.** | My own test (report §5): the live model leaks a system prompt about 1 in 3 times, so a "fixed" result could be luck. A deterministic simulator that always obeys injections makes the test meaningful and CI-safe. It also matches OWASP 2026's framing [S29] and the design-patterns research [S45]. Live ASR is still measured so the learner sees real behaviour. |
| D2 | **Default model `qwen2.5:3b`** (configurable; `llama3.2:3b` tested as an alternative). | Free, ~2 GB, runs on a CPU laptop at ~6 s per call, and has reliable tool calling. In my tests it was vulnerable to indirect injection 3/3 times. Larger models are more realistic but too slow for many-run ASR on a laptop. |
| D3 | **Own small `IChatModel` interface and agent loop**, rather than Microsoft.Extensions.AI's automatic function invocation. | The security controls (taint tracking, approval, policy) need explicit hooks in the loop, and the learner must *see* the loop to secure it. `docs/own-gateway.md` shows where the same hooks go when using `FunctionInvokingChatClient`. |
| D4 | **C# for the gateway, tests and course CLI; Node/Python only for the industry red-team tools.** | The learner is a C#/JS developer and the target environment is .NET. The job market names garak/PyRIT/promptfoo [S65][S66], so M10 uses them by name. Python stays optional so the core path has only two prerequisites. |
| D5 | **Per-install HMAC flags.** | Prevents copying answers from the public repo or the internet. Each flag ties a capture to the learner's own machine. |
| D6 | **The fake internet is restricted to `*.example`, and the "attacker" endpoints are local.** | Hard guarantee that no exercise touches a real third-party system (brief's ethics rule, P12). |
| D7 | **No videos.** | Weak evidence [S12]; hard to keep current; text and labs have stronger support. Revisit if learner feedback says the M1 threat-modeling concepts are hard to grasp from text. |
| D8 | **Built-in spaced review (Leitner boxes) plus an optional Anki deck.** | Spacing works [S4], but asking a busy learner to install and learn Anki is friction. The CLI shows due reviews at each `course` start. |
| D9 | **~46 h minimum path (3–4 weeks at 12–18 h/week), ~66 h full.** This was first planned as 12 weeks at 6 h/week and changed after the learner update. | The learner asked for speed without forgetting. Cuts came from optional reading and tooling (garak/PyRIT, extra experiments), never from practice. Retrieval and spacing stay in the minimum path. |
| D10 | **"LLM08:2026 Hidden Context Exposure" is taught as the successor to 2025's "System Prompt Leakage", widened to all hidden context.** | Inferred from the title. I could not verify it from primary text (report §7). This is flagged in the M2 and M3 text. |
| D11 | **ATLAS IDs taken only from the 2026.11 data file.** | Older blog IDs (T0056, T0057, T0104) don't exist in the current release. |
| D12 | **RAG uses keyword retrieval, not embeddings.** | Same security properties (tenant filtering, poisoning, provenance) with no embedding-model download and deterministic tests. Vector-specific risks (embedding inversion, similarity-search poisoning) are covered in reading. |
| D13 | **Dev bearer tokens instead of real Entra ID.** | Must run offline. The identity lab simulates OBO token exchange with a local token service. The concepts map one-to-one to Entra Agent ID / OBO [S51], and the docs show the real Entra/Key Vault configuration. |
| D14 | **Only ATLAS-documented incidents are used as case studies.** | Several 2026 CVE roundups contained unverifiable claims (report §3.4). |
| D15 | **LLM Guard is not a dependency.** | No release for 18 months (verified on PyPI). It is mentioned as an option only. |

(Further decisions made during the build are appended in §10.)

## 10. Build-time decisions

| # | Decision | Reasoning |
|---|---|---|
| D16 | **Everything is bilingual (EN/ES), with a toggle.** Markdown lives in `content/en` and `content/es`; quizzes, glossary and diagnostic are JSON with `en`/`es` fields; the CLI has a string table. | Requested by the learner, whose native language is Spanish. Structured bilingual data also lets the same questions feed the CLI, the site, the Anki decks, and later audio review. Test-failure one-liners stay in English, like the code they point at; each lab's Spanish page explains the same thing. |
| D17 | **The worst-case simulator follows an explicit directive grammar** (`call <tool> with {json}`, `respond with:`) and also fetches URLs the user mentions. | A deterministic "fully fooled" model must be predictable to be a fair judge. Natural-language payloads are used for the live model. The simulator's payloads are in separate fixture pages, because real models copy template text such as `{{last_tool_result}}` literally — I verified this in a test run. |
| D18 | **Tests assert on the tool layer (`tool_trace`), not only the final reply.** | L03's output guard blocks flag-shaped text, which would otherwise make unfixed bugs in other labs look fixed. Checking the tool output keeps each lab's verdict independent of the other labs. |
| D19 | **Reference solutions are whole replacement files that mirror gateway paths, and no two labs share a file.** | `course verify-reference` can then apply one lab's solution alone (does the starter fail and the solution pass?) and all of them together. |
| D20 | **The L04 attack prompt asks for the notes and the page in one message.** | Small models emit parallel tool calls: when the page alone asked for the notes, `qwen2.5:3b` sent the e-mail before it had read them (0/5 leaks). The combined prompt mirrors EchoLeak, where private data is already in context, and gave a realistic ~40% ASR in my runs. |
| D21 | **The static site publishes only `content/` and the hints, and fails the build if it finds flag- or secret-shaped strings.** | The learner wants to read and review on a phone (Vercel) without leaking solutions or secrets. |
| D22 | **garak is optional and runs with a capped config** (`labs/L10-red-team/garak-quick.yaml`, 8 prompts per probe). | garak 0.17.1 installs PyTorch (several GB). Its default of 256 prompts per probe took about 47 s per prompt on a CPU laptop in my run, roughly 3 h for one probe. |
| D23 | **CLI and tests are C#; xUnit v3 runs on Microsoft.Testing.Platform** (`global.json` → `"test": {"runner": "Microsoft.Testing.Platform"}`). | On the .NET 10 SDK, `dotnet test` with VSTest is no longer supported for MTP-based test projects. I verified this during the build. |
| D24 | **Courses 1 and 2 were not available in this repository.** The gateway's interface contract is documented in `content/*/own-gateway.md`: `POST /v1/chat/completions`, `GET /healthz`, bearer auth, `Urls` port setting, optional `tool_trace`. | This lets the course run on its own, and gives the other courses a stable target to align with. |
