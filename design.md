# Course design — Course 1: AI Engineering in .NET (Build an AI Gateway)

This document turns the evidence in [`research/report.md`](research/report.md) into a course. Principles P1–P12 are defined in §6 of that report. "Decisions" at the end record each judgment call and why it was made.

## 1. Who it is for, and the promise

- **Learner:** a working C# / JavaScript developer in Mexico who knows some SQL and studies alone. English is not their first language. The course does not re-teach C#, async, HTTP, DI or SQL. The learner later said they want to learn **as fast as possible without forgetting**, studying 2–3 h on most weekdays (12–18 h/week). The original brief assumed 5–8 h/week, so both paces are supported (D19).
- **Promise:** in about **4 weeks at 12–15 h/week** (fast track), or about 10 weeks at 5–8 h/week, the *minimum path* (~53 h) builds a working **AI gateway** in .NET 10. It offers chat, streaming, structured output, tool calling, MCP, routing with fallback, rate limiting, caching, cost tracking, OpenTelemetry tracing, RAG with citations, an eval suite and basic AI security. Every piece is covered by automated tests, and everything runs for free on your laptop.
- **What comes after:** Course 2 (deploy and run it: Docker, Kubernetes, GitLab CI, Terraform/AWS) or Course 3 (security specialization: attack and defend it). You choose one after this course. The capstone is shaped so either can pick it up (see [`capstone/CAPSTONE.md`](capstone/CAPSTONE.md)).

## 2. Learning objectives

"By the end, the learner can…". Each objective has at least one **automated, hands-on check** (test trait `Lab=NN` in `capstone/tests`). Conceptual objectives also have retrieval questions and flashcards, but those support the tests and never replace them.

| ID | Objective | Module | Automated check |
|---|---|---|---|
| O1.1 | Explain tokens, context windows and why the same prompt can give different outputs; predict the effect of temperature and "thinking" on tokens and latency | 01 | Live experiment script + quiz (supporting); `Lab=01` tests for O1.2–1.3 |
| O1.2 | Keep a conversation inside a token budget by trimming history while preserving the system prompt and latest turn | 01 | `ContextBudgetTests` |
| O1.3 | Compute the cost of a request from token usage and a price table, including cached-input pricing | 01 | `CostCalculatorTests` |
| O2.1 | Create provider clients (Ollama, any OpenAI-compatible API, AWS Bedrock) behind `IChatClient` from environment configuration | 02 | `ChatClientFactoryTests` |
| O2.2 | Expose a provider-agnostic `/v1/chat` endpoint that maps DTOs to `ChatMessage`s and returns usage | 02 | `ChatEndpointTests` |
| O3.1 | Get **validated** structured output (JSON schema) and repair once on failure | 03 | `StructuredExtractorTests` |
| O3.2 | Stream tokens to clients with Server-Sent Events and handle cancellation | 03 | `StreamingEndpointTests` |
| O3.3 | Write a prompt with clear role, task, constraints, format and examples, and keep it under version control | 03 | `PromptTemplateTests` |
| O4.1 | Expose C# functions as tools, restricted per client by an allowlist | 04 | `ToolRegistryTests` |
| O4.2 | Run a bounded tool-calling loop and explain the agent loop it implements | 04 | `ToolLoopTests` |
| O5.1 | Build an MCP server (from the `dotnet new mcpserver` template pattern) exposing gateway capabilities | 05 | `McpServerTests` |
| O5.2 | Consume tools from an MCP server and route them through the same allowlist | 05 | `McpToolSourceTests` |
| O6.1 | Route a model alias to an ordered list of provider deployments | 06 | `ModelRouterTests` |
| O6.2 | Fall back to the next provider on transient failures, and not on client errors | 06 | `FallbackChatClientTests` |
| O6.3 | Rate-limit per API key with a token bucket and return `429` with `Retry-After` | 06 | `RateLimitingTests` |
| O6.4 | Cache only safe-to-cache responses (deterministic settings, no tools) | 06 | `CachePolicyTests` |
| O7.1 | Track tokens and cost per API key and per model through a `DelegatingChatClient` | 07 | `UsageTrackingTests` |
| O7.2 | Emit OpenTelemetry traces/metrics with `gen_ai.*` attributes without logging prompt content by default | 07 | `TelemetryTests` |
| O7.3 | Load secrets only from environment/secret stores and redact them from logs | 07 | `SecretRedactionTests` |
| O8.1 | Chunk Markdown by headings with overlap, keeping source metadata | 08 | `ChunkerTests` |
| O8.2 | Embed and retrieve with cosine similarity (top-k, threshold) | 08 | `VectorIndexTests` |
| O8.3 | Answer with numbered citations and reject citations that point to sources not retrieved | 08 | `RagServiceTests` |
| O9.1 | Build an eval dataset and code-based evaluators (exact, contains, JSON-valid, citation-valid) | 09 | `EvaluatorTests` |
| O9.2 | Use an LLM-as-judge with a binary rubric, and reduce position bias by swapping order | 09 | `JudgeTests` |
| O9.3 | Gate a change on a pass-rate threshold (regression test for prompts) | 09 | `EvalRunnerTests` |
| O10.1 | Redact PII (emails, phone numbers, card numbers via Luhn, CURP) before it leaves the gateway | 10 | `PiiRedactorTests` |
| O10.2 | Explain direct and indirect prompt injection, screen obvious attacks, and wrap untrusted content | 10 | `InjectionScreenTests` |
| O10.3 | Detect the "lethal trifecta" in a tool configuration and refuse it | 10 | `TrifectaTests` |
| O11.1 | Prepare a repo for AI coding agents (`AGENTS.md` with commands, conventions, boundaries) | 11 | `AgentsMdTests` |
| O11.2 | Review an AI-generated change: write tests that expose its defects, then fix them | 11 | `lab check 11` (mutation-style: your tests must fail on the agent's version and pass on yours) |
| OE1 | *(Extension)* Build a multi-step agent workflow (planner → writer → reviewer loop) with Microsoft Agent Framework | E1 | `AgentWorkflowTests` |
| OE2 | *(Extension)* Do the model-call, RAG and eval labs in Python | E2 | `pytest` per lab |

## 3. Diagnostic: skip what you already know

[`course/diagnostic.md`](course/diagnostic.md) has two parts:

1. **Ten quick questions** (5 minutes). Each question maps to a module. If you answer one confidently *and* correctly (answers are folded underneath), you are a candidate to skip that module.
2. **Proof by test.** The real diagnostic is the lab itself. Run `dotnet run tools/lab.cs -- check NN`. If you can make that lab's tests pass in under 30 minutes without reading the module, skip the reading and just add its flashcards to your deck. This follows the expertise-reversal finding [L5]: experienced learners should not be forced through worked examples.

## 4. Module map

**Minimum path (core)**: Modules 00–11, ~53 h. **Extensions**: E1–E3, done after or alongside the core, never required.

```mermaid
graph LR
  M00[00 Setup] --> M01[01 LLM behavior]
  M01 --> M02[02 IChatClient]
  M02 --> M03[03 Prompts/Structured/Streaming]
  M03 --> M04[04 Tool calling]
  M04 --> M05[05 MCP]
  M02 --> M06[06 Routing/Fallback/Limits/Cache]
  M06 --> M07[07 Observability & cost]
  M03 --> M08[08 RAG]
  M08 --> M09[09 Evals]
  M04 --> M10[10 Security essentials]
  M08 --> M10
  M07 --> M11[11 Working with AI coding agents]
  M09 --> M11
  M04 --> E1[E1 Agents - Agent Framework]
  M09 --> E2[E2 Python transfer labs]
  M02 --> E3[E3 Cloud providers - paid/free tier]
```

| # | Module | Est. hours | Depends on | Week (standard, 5–6 h/wk) |
|---|---|---|---|---|
| 00 | Setup, repo tour, study plan, AI coding agent setup | 2 | — | 1 |
| 01 | How LLMs behave: tokens, context, non-determinism, cost, latency, model choice | 3 | 00 | 1 |
| 02 | Calling models behind `IChatClient` (Ollama, OpenAI-compatible, Bedrock) | 5 | 01 | 2 |
| 03 | Prompt design, structured output, streaming | 6 | 02 | 3 |
| 04 | Tool / function calling and the agent loop | 4 | 03 | 4 |
| 05 | MCP: build and consume a server | 4 | 04 | 5 |
| 06 | Gateway core: routing, fallback, rate limiting, caching | 7 | 02 | 6 |
| 07 | Observability, cost tracking, secrets | 4 | 06 | 7 |
| 08 | RAG: chunking, embeddings, vector search, citations | 7 | 03 | 8 |
| 09 | Evals: datasets, code checks, LLM-as-judge, regression gates | 5 | 08 | 9 |
| 10 | AI security essentials: injection, leakage, the lethal trifecta | 3 | 04, 08 | 10 |
| 11 | Working with AI coding agents: directing and reviewing | 3 | 07, 09 | 10 |
| | **Minimum path total** | **~53 h** | | **~10 weeks** standard · **~4 weeks** fast track (12–15 h/wk) |
| E1 | Agents and multi-step workflows (Microsoft Agent Framework) | 6 | 04 | ext. |
| E2 | Python transfer labs: model call, RAG, evals | 4 | 09 | ext. |
| E3 | Cloud providers: Gemini (free tier) / AWS Bedrock (**paid**, ≈ US$0.05–0.50 for the whole lab) | 2 | 02 | ext. |

Hour estimates include reading, the lab, the quiz and flashcard reviews. Every module is split into **steps of 45 min–2.5 h**, each with its own test filter (`check NN.N`), so a session after work always ends in a green, tested state. The fast-track schedule (20 sessions of 2–3 h, including one dedicated review session) is in [`course/study-plan.md`](course/study-plan.md). **The whole minimum path ends in a working gateway** (`dotnet run` → chat, stream, tools, MCP, RAG, telemetry, guards).

### Module anatomy (the same every time)

Each `course/modules/NN-*/README.md` follows this order. The evidence for each step is in brackets.

1. **Warm-up (5 min):** 3 retrieval questions on *earlier* modules [L1][L2][L4]. This is where spacing and interleaving happen [L7].
2. **Why it matters (1 paragraph):** a real production failure or job-market link.
3. **Predict first:** a short question to answer before reading or running anything [L9].
4. **Concepts:** short sections with a diagram beside the text it explains [L16]. Jargon is defined on first use.
5. **Worked example:** fully working code from the capstone, explained line by line [L5][L6].
6. **Lab:** faded version. The TODOs live in the capstone. Run `lab check NN` for immediate test feedback [L13]. Hints are folded; the solution is in `solutions/`.
7. **Agent drill:** one task to do with an AI coding agent, plus a review checklist (P12).
8. **Retrieval check:** 5–8 questions answered *before* opening the folded answers. Questions mix in decisions from earlier modules [L7].
9. **Flashcards:** the module's cards are in `course/flashcards/deck.tsv` (tag `mNN`).
10. **Going further:** official docs, and extension pointers.

## 5. Format choices and the evidence for them

| Format | Used for | Why (evidence) |
|---|---|---|
| **Markdown lessons in the repo** (render on GitHub or in any editor) | Concepts, worked examples | Searchable, diffable, easy to keep current; Mayer's coherence/segmenting principles [L16] |
| **Mermaid diagrams** inline | Architecture, data flows, agent loop, RAG pipeline | Text-based, so they are versioned and fixable with one edit; placed next to the text (contiguity/signaling) [L16][L17] |
| **English + Spanish** (every lesson has a `.es.md` twin) | Everything learner-facing | D18 |
| **Capstone with TODOs + xUnit tests** | Every skill objective | Active learning [L8], scaffolded project-based learning [L10][L11], faded examples [L5][L6], immediate feedback [L13] |
| **Fake model clients in tests** (`ScriptedChatClient`, `HashingEmbeddingGenerator`) | Deterministic, offline, free grading | Fast feedback loop. No model variance, so a failing test means the learner's code is wrong, not the model |
| **Live checks** (`lab live NN`, tests with `Category=Live`) | Seeing real model behavior (non-determinism, latency, token use) | Some lessons only land when you see a real model; kept separate so grading stays deterministic |
| **`dotnet run file.cs` experiments** (.NET 10 file-based apps) | Quick "predict then run" experiments | Replaces deprecated Polyglot Notebooks [T10]; zero project setup |
| **Retrieval questions with folded answers** | Every module | Practice testing [L1][L2] |
| **Anki-importable flashcard deck** (TSV, tagged by module) | Spaced review of concepts and vocabulary | Spacing [L4]; FSRS recommended [L21] |
| **Interleaved "which technique?" scenarios** | From Module 05 on, and in `course/review/interleaved.md` | Interleaving helps discriminate similar categories [L7] |
| **Weekly plan with if-then intentions** | `course/study-plan.md` | Implementation intentions d = 0.65 [L15]; dropout research [L20] |
| **Progress table** (`lab progress`) | Motivation, overview | Visible progress; early wins [L20] |
| **Optional Python labs** with pytest | Transfer to the Python-heavy market | Job postings [J1–J3] |
| **No produced video** | — | See Decision D2 |
| **Static website with an EN/ES toggle** (`site/`, `npm run build`) | Reading, quizzes and flashcards on a phone, in either language | Spacing works best with short, frequent reviews that fit in dead time [L4]; touch-friendly quizzes make retrieval practice possible away from the laptop [L2]. Bilingual because English is the learner's second language (D18) |

## 6. How learning is assessed

- **Primary: automated tests.** Each lab has one or more test classes tagged `[Trait("Lab","NN")]`. `lab check NN` runs them and prints pass/fail with hints. Tests check behavior, not implementation details, so different correct solutions pass.
- **Mutation-style review check (Module 11).** The learner's own tests must *fail* on the provided AI-generated version and *pass* on their fix. This tests the skill of reviewing, not only of writing.
- **Eval suite (Module 09)** doubles as an assessment of the gateway's AI behavior, run against the live local model (`lab live 09`), with a pass-rate threshold.
- **Solutions are verified.** `lab verify` copies the capstone to a temp folder, applies all `solutions/`, and runs the full suite, which must be all green. It also confirms that every lab's tests **fail** on the untouched starter, so a test that would pass without the learner's work is caught.
- **Supporting (not graded):** retrieval questions, flashcards, the diagnostic.
- **Capstone done =** `lab progress` all green + `lab live 09` meets threshold + the app answers `GET /health/ready`.

## 7. Keeping the course current

1. **All package versions live in one file**, `capstone/Directory.Packages.props`. `lab outdated` runs `dotnet list package --outdated` on it.
2. **Version claims in the text are dated** ("as of 2026-12-01") and link to NuGet or official docs, not blogs.
3. **Grading tests use fakes**, so model updates never break grading. Only `Category=Live` checks touch models.
4. **CI recipe** (`.github/workflows/course-ci.yml`, also usable as a GitLab job; see Decisions): runs `lab verify` weekly and on every PR. A library breaking change shows up as a red build before a learner hits it.
5. **Generated, checked artifacts:** lab starters are generated from `solutions/` (`tools/maintainer/starters.py check`), quiz pages and Anki decks from `course/data/*.json` (`build_study_data.py --check`), and the site is checked for missing translations and leaks (`site: npm test`). CI runs all three, so the copies can't drift.
6. **Quarterly review checklist** in `CONTRIBUTING.md`: re-run the research table in report §3, check deprecations (as happened to Polyglot Notebooks and `Microsoft.Extensions.AI.Ollama`), and bump pins.
7. **Fast-moving areas are isolated**: MCP spec revisions, Agent Framework (E1) and OpenTelemetry GenAI conventions are each confined to one module, with a "this changes fast" note.

## 8. Decisions

| # | Decision | Reasoning |
|---|---|---|
| D1 | **Target .NET 10 LTS**, not .NET 11 | .NET 8/9 hit end of support on Nov 10 2026. .NET 11 is STS (18 months); .NET 10 LTS is supported until Nov 2028, which covers Courses 2 and 3 and matches what enterprises run. All libraries used also target net10.0. Upgrading is a one-line change in `Directory.Build.props` |
| D2 | **No produced video** | Evidence favors doing over watching [L8]; engagement is not learning [L19]; video can't be grepped or patched when an API is renamed (this happened twice in 2026: Polyglot, `Microsoft.Extensions.AI.Ollama`). Optional links to official short videos are allowed. If video is added later, it should be 3–6 min screen recordings scripted from the module text, regenerated from the script when the API changes, and never the only place a fact lives |
| D3 | **TODOs live in the capstone itself** (one growing codebase) rather than in separate per-lab projects | The prompt requires a capstone that grows module by module, and labs that have starter/solution/tests. Putting the TODOs in the capstone means the learner's lab work *is* their gateway, and nothing is duplicated. Starter = the TODO file in `capstone/`; solution = the same path under `solutions/labNN/`; tests = `capstone/tests` with `Lab=NN`. `lab reference <dir>` produces the complete reference gateway for Courses 2/3 if the learner's own copy is incomplete |
| D4 | **Microsoft Agent Framework (1.28) for agents**, as an extension | It reached GA in April 2026 and is Microsoft's stated successor to Semantic Kernel and AutoGen, which are now in maintenance mode [T3][T4]. It is built on `IChatClient`, so the core skills transfer directly. It is an *extension* (not core) because the core already teaches the agent loop through tool calling (Module 04), and Agent Framework moved from 1.0 to 1.28 in eight months, so the core stays stable |
| D5 | **Ollama is the default provider; `qwen3:1.7b` (chat) + `all-minilm` (embeddings)** | Free and local. qwen3 supports tool calling. 1.7B parameters (~1.4 GB) runs on an 8 GB laptop without a GPU. all-minilm is 45 MB. Learners with more RAM can use `qwen3:8b`. Verified working with OllamaSharp 5.5.2 |
| D6 | **No GitHub Models** | Its status is uncertain: official docs and third-party retirement claims disagree [T13]. "Free cloud" is offered through the generic OpenAI-compatible provider (Gemini free tier, E3) |
| D7 | **Grading uses fakes, never live models** | Deterministic, offline and free. Live behavior is explored separately (`lab live`) |
| D8 | **Own small vector index and eval harness in labs** instead of only using `VectorData` / `Microsoft.Extensions.AI.Evaluation` | You only understand a library's choices after writing the simplest version yourself. Both libraries are introduced as the production next step. The official in-memory VectorData connector is still preview [T6] |
| D9 | **Single ASP.NET Core project** with feature folders (plus an evals project and tests) | Keeps the learner's cognitive load on AI concepts, not solution plumbing. It is easy for Course 2 to containerize (one image) |
| D10 | **AI coding agents: a module (11) *and* a thread** | Requested by the course owner and supported by J8. `AGENTS.md` is set up in Module 00; every module has an "agent drill"; Module 11 assesses review skill with a mutation-style check |
| D11 | **Python labs are optional (E2) and dependency-light** (`openai` + `pytest`) | Transfer to the Python-heavy job market without doubling the course. Uses Ollama's OpenAI-compatible endpoint, so the same local models work |
| D12 | **AWS Bedrock provider included but optional** | Matches the kind of system the learner will meet at work and in Course 2 (AWS). It costs money, so it is never required. Unit-tested offline (client construction only) |
| D13 | **Agents (Agent Framework) and Bedrock/Gemini are extensions; MCP is core** | MCP is the interoperability layer for tools across the ecosystem, and it builds directly on Module 04 in 4 h. Moving it out would leave a gap that Course 3 (agent/MCP security) needs |
| D14 | **CI example targets GitHub Actions; the GitLab equivalent is documented** | The repo may be public on GitHub. Course 2 teaches GitLab CI properly, so we don't pre-empt it |
| D15 | **Plain English, Mexico-friendly examples** (MXN prices, CURP in PII redaction, Spanish/English mixed test data) | Relevance helps motivation. The learner reads English well, but real inputs at work will be bilingual |
| D16 | **xUnit 2.9.3, not xunit.v3** | The template default; most docs and Stack Overflow answers use it; fewer surprises for a self-taught learner |
| D17 | **Course 3 is an optional specialization; Module 10 stays essential-only** | Per the course owner: after Course 1 the learner chooses Course 2 or Course 3 |
| D18 | **All learner-facing material in English and Spanish, with a toggle**; code, test names and tool output stay in English | Requested by the learner (English is not their first language). Reading in your first language lowers extraneous cognitive load [L16]. Code stays English because that is what their workplace and the job market use. Technical terms (token, prompt, embedding…) are kept in English in the Spanish text and explained on first use, so the learner learns the words they'll meet at work. GitHub readers switch with a link at the top of each page; the website has an EN/ES button that remembers the choice. `research/report.md` and `design.md` are English-only (reference material for maintainers and evaluators, not lessons) and the site says so |
| D19 | **Fast track as the default plan: ~4 weeks, 20 sessions of 2–3 h, each ending green, with 10–15 min of flashcards at the start of every session and one dedicated review session** | The learner wants maximum speed without forgetting. Speed comes from cutting waste: no re-teaching of C#, a diagnostic to skip known modules, short steps, and offline graders with instant feedback. Retention comes from daily spaced retrieval [L1][L2][L4]. Massing everything into a few days would trade retention for speed [L4] |
| D20 | **Website built by a ~250-line Node script with one dependency (`marked`)**, not a docs framework | One documented command (`npm run build`), no paid services or secrets, and it builds only from `course/` Markdown and JSON (never `solutions/` or code). That separation is checked by `npm test`. A framework (Docusaurus, VitePress) would add hundreds of dependencies to keep current for no benefit at this size. Deployable to Vercel with the included `vercel.json` |
| D21 | **Starters fail safe**: a starter that sits in the request pipeline (cache policy, rate limit, PII redaction, usage tracking, injection screen, telemetry) is a pass-through or deliberately unsafe default, not an exception | The gateway runs end-to-end from day one, so the learner can always `curl` it, and the tests prove the missing behavior (e.g. "PII reaches the provider"). New features with no safe default (RAG, structured output) throw `NotImplementedException`, which the gateway maps to HTTP 501 with a "this is a lab TODO" message |
| D22 | **Module 00 has no graded test**; its check is `lab doctor` | Module 00 is installation and planning. A test there would only check that files exist. The first graded test (01.1) is reachable within 15 minutes of cloning |
| D23 | **Quizzes and flashcards are structured JSON** (`course/data/`), rendered to Markdown, Anki and the website | One source of truth, and ready for future audio review (the evaluator brief asked for this) |
