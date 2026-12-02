# Course 1 — AI Engineering in .NET: Build an AI Gateway

**English** · [Español](README.es.md)

A self-paced, hands-on course for working C# developers. You build a production-shaped **AI gateway**, a .NET 10 service between applications and model providers, one tested component at a time. Everything runs **free on your laptop** (Ollama + local models). Paid cloud steps are optional and labelled with a cost estimate.

**You will be able to:** call models behind a provider-agnostic abstraction (`Microsoft.Extensions.AI`), get validated structured output, stream, run tool calls, build and consume an MCP server, add RAG with citations, measure quality with evals, run routing, fallback, rate limits, caching, cost tracking and OpenTelemetry, apply the essentials of AI security, and direct and review AI coding agents. ([Full objectives](design.md#2-learning-objectives).)

**Minimum path:** ~53 h → **about 4 weeks** at 2–3 h on most weekdays, or ~10 weeks at 5–8 h/week. It ends in a working gateway. [Study plan](course/study-plan.md) · [Skip what you know](course/diagnostic.md)

**Read it online (phone-friendly, English/Español toggle):** https://ai-gateway-courses.vercel.app/en/c1/ — the shared site for all three courses; it redeploys automatically on every push to `main`. Your progress (modules marked done, latest quiz scores, where you left off) is saved in your browser; the home page shows it and lets you copy a progress code to move it to another device.

**Series:** Course 1 (this one) builds the gateway. Then choose **Course 2** (deploy and run it: Docker, Kubernetes, GitLab CI, Terraform on AWS) or **Course 3** (security specialization: attack and secure it). The contract between them is [CAPSTONE.md](CAPSTONE.md).

---

## Clone to first lab in under 15 minutes

You need the **.NET 10 SDK** ([download](https://dotnet.microsoft.com/download/dotnet/10.0)) and Git. Ollama is only needed for the live parts. The graded labs run offline.

```bash
git clone https://github.com/enrikeyaeldev-eng/courses.git
```

```bash
cd courses/course-1-ai-engineering
```

> **Branch:** the course is on `main` (the default branch, which you get after cloning). If you switched branches before, run `git checkout main` and `git pull`. Other `claude/...` branches belong to other courses or are work in progress.

```bash
dotnet run tools/lab.cs -- doctor
```

`doctor` checks the SDK, Ollama and the models. It's fine if Ollama shows FAIL for now. Build and run the first lab's tests (the first build restores packages: 1–3 minutes):

```bash
dotnet run tools/lab.cs -- check 01.1
```

You'll see 5 failing tests that say `NotImplementedException: LAB 01.1 …`. That's the starting point. Open `capstone/src/AiGateway/Llm/ContextBudget.cs`, read the doc comment (the spec), and start [Module 01](course/modules/01-llm-behavior/README.md). When `check 01.1` is green, you've finished your first step.

Then, when you have 20 minutes for downloads, install the free local models for the live parts ([Module 00](course/modules/00-setup/README.md)):

```bash
ollama pull qwen3:1.7b
```

```bash
ollama pull all-minilm
```

> Windows: all commands work in PowerShell. Use `curl.exe` instead of `curl`, or the ready-made requests in `capstone/requests.http`.

## How it works

| Piece | Where |
|---|---|
| Lessons (concept → worked example → lab → agent drill → retrieval check) | [`course/modules/`](course/modules/) — start at [00 Setup](course/modules/00-setup/README.md) |
| The gateway you build (TODOs marked `// TODO LAB NN.N`) | [`capstone/`](capstone/) |
| Graders: offline tests with fake models, instant feedback | `capstone/tests/` · `dotnet run tools/lab.cs -- check NN` |
| Your progress | `dotnet run tools/lab.cs -- progress` |
| Real-model checks and evals (free, local, slow) | `dotnet run tools/lab.cs -- live` |
| Reference solutions (look after a real attempt) | [`solutions/`](solutions/) · `dotnet run tools/lab.cs -- solution 06.2` |
| Flashcards (Anki, English and Spanish) and quizzes | [`course/flashcards/`](course/flashcards/), `quiz.md` in each module |
| Optional Python versions of 3 labs | [`python/`](python/) |
| Readable on your phone: static course website (EN/ES toggle) | [`site/`](site/) — `cd site && npm install && npm run build` |
| Instructions for AI coding agents | [`AGENTS.md`](AGENTS.md) |

## Modules

| # | Module | Hours |
|---|---|---|
| 00 | [Setup, repo tour, study plan, AI coding agents setup](course/modules/00-setup/README.md) | 2 |
| 01 | [How LLMs behave: tokens, context, non-determinism, cost, latency](course/modules/01-llm-behavior/README.md) | 3 |
| 02 | [Calling models behind `IChatClient`](course/modules/02-ichatclient/README.md) | 5 |
| 03 | [Prompt design, structured output, streaming](course/modules/03-prompts-structured-streaming/README.md) | 6 |
| 04 | [Tool calling and the agent loop](course/modules/04-tool-calling/README.md) | 4 |
| 05 | [MCP: build and consume a server](course/modules/05-mcp/README.md) | 4 |
| 06 | [Gateway core: routing, fallback, rate limiting, caching](course/modules/06-gateway-core/README.md) | 7 |
| 07 | [Observability, cost tracking, secrets](course/modules/07-observability-cost/README.md) | 4 |
| 08 | [RAG: chunking, embeddings, vector search, citations](course/modules/08-rag/README.md) | 7 |
| 09 | [Evals: datasets, code checks, LLM-as-judge, regression gates](course/modules/09-evals/README.md) | 5 |
| 10 | [AI security essentials](course/modules/10-security/README.md) | 3 |
| 11 | [Working with AI coding agents](course/modules/11-ai-coding-agents/README.md) | 3 |
| E1 | *Extension:* [Agents with Microsoft Agent Framework](course/modules/e1-agents/README.md) | 6 |
| E2 | *Extension:* [Python transfer labs](course/modules/e2-python/README.md) | 4 |
| E3 | *Extension:* [Cloud providers (Gemini free tier / Bedrock, paid)](course/modules/e3-cloud-providers/README.md) | 2 |

## Troubleshooting

| Symptom | Fix |
|---|---|
| `Reflection-based serialization has been disabled` when running a single `.cs` file | Add `#:property PublishAot=false` under the `#:package` line (file-based apps default to Native AOT settings). |
| A live call fails after ~100 s with `TaskCanceledException` | The first call loads the model into memory, and slow CPUs or a busy machine can exceed OllamaSharp's 100 s HTTP timeout. Close heavy apps, retry (the second call is faster), or use `qwen3:0.6b`. |
| Answers are very slow or very long | qwen3 "thinks" by default. The gateway turns it off for Ollama; in your own code set `ChatOptions.Reasoning = new() { Effort = ReasoningEffort.None }` (Module 01 explains why). `/no_think` in the prompt no longer works. |
| `check` prints `The code does not compile` | Fix the compiler errors it lists. Each `TODO LAB` must still return the declared type. |
| Port 5080 already in use | `ASPNETCORE_URLS=http://localhost:5090 dotnet run --project capstone/src/AiGateway` |
| Gateway refuses to start: "lethal trifecta" | A client's `AllowedTools` combines private data, untrusted content and external communication. That's on purpose: see Module 10. |
| `401` from the gateway | Send `Authorization: Bearer dev-key-change-me`, and run with the `http` launch profile (Development) so the demo client exists. |

## Cost

**Free by default.** Local models via Ollama. Graded tests use fakes and need no network. The only paid step is optional Extension E3 Option B (AWS Bedrock, estimated **US$0.05–0.50** in total). It says so where it appears.

## Why the course looks like this

It's built on evidence about how adults learn technical skills: retrieval practice, spacing, worked examples that fade into problems, immediate feedback, and doing over watching. The evidence and sources are in [research/report.md](research/report.md); the design and every judgment call are in [design.md](design.md). The builder's own verification is in [evaluation/self-check.md](evaluation/self-check.md).

## Versions (verified 2026-12-01)

.NET 10 LTS (SDK 10.0.404) · Microsoft.Extensions.AI 11.0.1 · OllamaSharp 5.5.2 · ModelContextProtocol 2.4.0 · Microsoft.Agents.AI 1.28.0 · OpenTelemetry 1.21.0 · Ollama 0.40.19 · Python 3.13 + openai 3.61.0. All .NET package versions are in [`capstone/Directory.Packages.props`](capstone/Directory.Packages.props).

## License

Content and code are for personal study. The handbook documents in `capstone/data/handbook/` and all company scenarios are fictional.
