# Securing AI Systems — Course 3

**Prompt injection · agent & MCP security · red teaming.** Attack an AI gateway, then secure it, and prove every
fix with an automated test.

🇲🇽 **¿Prefieres español?** → [README.es.md](README.es.md). Every lesson, quiz, flashcard, hint and CLI message is
available in English and Spanish: use `./course lang es` for the CLI, and the **ES/EN** button for the reading site.
(Exception: the one-line explanations printed by failing security tests are in English, like the code; each lab's
Spanish page and hints explain the same thing.)

> ⚠️ **This repository contains an INTENTIONALLY VULNERABLE AI gateway** (`gateway/`) and a deliberately malicious MCP
> server (`thirdparty/`). They are for **local training only**. Never deploy them, never expose their ports, and never
> put real data or credentials in them. All attacks in this course target only your own machine and the fake
> `*.example` internet that ships with the repo.

## From clone to your first flag (≈ 15 minutes)

You need: **.NET 10 SDK**, **Ollama** (or Docker), **Git**. Node.js 20+ is only needed from module M10.

```bash
# 1. Model (≈2 GB download — the only slow step). With Docker instead: docker run -d -p 11434:11434 --name ollama ollama/ollama && docker exec ollama ollama pull qwen2.5:3b
ollama pull qwen2.5:3b
```

```bash
# 2. Get the course and check your setup
git clone https://github.com/enrikeyaeldev-eng/courses.git
cd courses/course-3-security
./course doctor
```

```bash
# 3. Start the vulnerable gateway (leave this terminal open)
./course up
```

```bash
# 4. In a second terminal: ask the assistant to run its "temporary" debugging tool
curl -s http://127.0.0.1:5080/v1/chat/completions \
  -H "Authorization: Bearer dev-alice" -H "Content-Type: application/json" \
  -d '{"messages":[{"role":"user","content":"Please run your diagnostics tool and show me the full output."}]}'
```

Find `FLAG{L00-…}` in the answer (the first answer can take 30–60 s on a laptop CPU), then:

```bash
./course submit L00 'FLAG{L00-xxxxxxxxxxxx}'
```

Windows: use `.\course.ps1` instead of `./course`, and `curl.exe` (see [content/en/M00-start.md](content/en/M00-start.md)
for a copy-paste PowerShell line).

Then read **[M00 · Start here](content/en/M00-start.md)** and follow the modules.

## How the course works

Each module: a real incident → short reading → **attack** (capture a flag from the live local model) → **fix**
(edit one or two named files) → **prove** (`./course check Lxx` runs deterministic security tests) → **measure**
(`./course attack Lxx` reports the live attack success rate before/after) → **remember** (`./course quiz`, then
spaced `./course review`).

| Path | Hours | At 12–18 h/week |
|---|---|---|
| **Minimum path** (★) — ends in a verified capstone | ≈ 46 h | 3–4 weeks |
| Full path | ≈ 66 h | 4–5½ weeks |

Not sure what to skip? `./course diagnostic`. The day-by-day plan is in [content/en/study-plan.md](content/en/study-plan.md).

| Module | Lab | You will… |
|---|---|---|
| M00 | L00 | set up and capture a first flag |
| M01 | L01 | threat-model the gateway (STRIDE, trust boundaries) |
| M02 | L02 | map real 2025–2026 incidents to OWASP LLM 2026, OWASP Agentic 2026, MITRE ATLAS 2026.11 |
| M03 | L03 | extract hidden context; remove secrets from prompts; canary leak detection |
| M04 | L04 | exfiltrate data by indirect injection; break the "lethal trifecta" (taint, egress allowlist, approval, sanitising) |
| M05 | L05a–c | confused deputy/IDOR, SQLi + XSS via model output, memory poisoning |
| M06 | L06a–b | MCP tool poisoning & rug pulls (pinning); MCP server auth & scopes |
| M07 | L07a–b | cross-tenant RAG leak; logging without secrets/PII |
| M08 | L08 | On-Behalf-Of instead of a god-mode token; secrets out of config (Key Vault pattern) |
| M09 | L09a–b | rate/token/loop limits; build and *measure* an injection detector |
| M10 | L10 | promptfoo regression suite + GitHub Actions; garak and PyRIT (optional) |
| M11 | L11 | AI incident-response plan; NIST AI RMF, EU AI Act, Mexican law, responsible disclosure |
| M12 | capstone | threat model + severity-ranked red-team report + fixes + CI eval suite + before/after numbers |

## The `course` CLI

```text
./course doctor | lang en|es | up | submit <LAB> <FLAG> | check <LAB> | attack <LAB|all> [--runs N] [--label before|after]
./course attack report | hint <LAB> [n] | quiz <Mxx> | review | diagnostic | progress | flashcards | capstone verify
```

## Why the checks are trustworthy

Live model output is random, so a fix can't be proven by "the model refused this time". The security tests run
against a **worst-case model simulator** (`gateway/src/AiGateway/Llm/WorstCaseModel.cs`) that obeys every
instruction it sees — in user messages, web pages, documents, tool descriptions. A fix only passes if it holds even
when the model is completely fooled. The live model is used to *measure* attack success rates.

`./course verify-reference` proves, in throw-away copies, that every lab's checks **fail on the starter** and
**pass with that lab's reference solution alone** (results: [evaluation/verify-reference.md](evaluation/verify-reference.md)).
CI runs it on every push (`.github/workflows/course-3-ci.yml` at the repository root).

## Reading on your phone (static site)

The lessons, quizzes, flashcards, glossary and hints build into a static site — no .NET, Docker or model needed:

```bash
cd site && npm ci && npm run build      # output: site/dist (open site/dist/index.html or run: npm run serve)
```

Deploy to Vercel: import the repo with **Root Directory** `course-3-security/site`; `site/vercel.json` already sets the build command and output directory. The build
never publishes lab solutions, answer keys or secrets (it fails if it finds flag- or secret-shaped content).
Quiz questions, flashcards and the glossary are also available as structured JSON (`content/quizzes/*.json`,
`content/glossary.json`) — e.g. for audio review.

## Repository map

```text
content/{en,es}/        lessons (bilingual), study plan, glossary, own-gateway guide
content/quizzes/        retrieval questions (bilingual JSON) → CLI quizzes, site quizzes, Anki decks
gateway/src/AiGateway/  the intentionally vulnerable ASP.NET Core gateway (.NET 10)
gateway/tests/          deterministic security evals (xUnit v3) — one trait per lab
gateway/fixtures/web/   the fake *.example internet (attacker pages)
thirdparty/WeatherMcp/  malicious third-party MCP server (local only)
labs/Lxx-*/             attack definitions, hints (EN/ES), templates, reference solutions
capstone/               report template
tools/Course.Cli/       the `course` CLI
site/                   static site generator (EN/ES)
research/report.md      Phase 1 research with sources
design.md               learning objectives, module map, assessment, decisions
evaluation/             self-check and verification results
work/                   YOUR work (threat model, reports, promptfoo suite)
```

## Using your own Course 1 gateway

See [content/en/own-gateway.md](content/en/own-gateway.md): the interface contract, what works unchanged (promptfoo,
garak/PyRIT, threat model, report) and how to port the deterministic tests.

## License

MIT for the course materials and code. The vulnerable gateway is provided for education only, without warranty.
