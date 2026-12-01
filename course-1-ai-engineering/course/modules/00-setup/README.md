# Module 00 — Setup, repo tour and study plan

**English** · [Español](README.es.md)

**Time:** ~2 h (one session) · **You finish with:** the toolchain working, a first model call from C#, a study plan, and an AI coding agent that knows the repo.

## Why it matters

Most people who start a self-paced course never finish it, and half never get past the first page ([research §1.4](../../../research/report.md#14-self-paced-dropout)). The two best predictors you control are an **early win** and a **concrete plan**. This module gives you both in one session.

## 1. Install (≈ 20 min, mostly downloads)

| Tool | Why | Command / link |
|---|---|---|
| .NET 10 SDK | Everything | https://dotnet.microsoft.com/download/dotnet/10.0 — check with `dotnet --version` (10.0.x) |
| Ollama | Free local models | https://ollama.com/download — then `ollama serve` if it isn't running already |
| Models | ~1.5 GB total | `ollama pull qwen3:1.7b` and `ollama pull all-minilm` |
| An editor | | VS Code + C# Dev Kit, Visual Studio 2026, or Rider |
| *(optional)* Python 3.11+ | Extension E2 | |
| *(optional)* Node.js 20+ | Building the course website | |

> **Hardware.** `qwen3:1.7b` runs on any laptop with 8 GB RAM, no GPU needed. Expect a short reply in 2–30 s on a CPU. With 16 GB+ RAM, try `qwen3:8b` for better answers: set `Gateway__Providers__local__Model=qwen3:8b`.

Check everything at once:

```bash
dotnet run tools/lab.cs -- doctor
```

## 2. First model call (≈ 10 min)

Create `hello.cs` anywhere (it is a .NET 10 *file-based app*: no project needed):

```csharp
#:package OllamaSharp@5.5.2
#:property PublishAot=false
using Microsoft.Extensions.AI;
using OllamaSharp;

IChatClient chat = new OllamaApiClient(new Uri("http://localhost:11434"), "qwen3:1.7b");
var response = await chat.GetResponseAsync("Explain what an AI gateway is in one sentence.");
Console.WriteLine(response.Text);
Console.WriteLine($"Tokens: {response.Usage?.InputTokenCount} in, {response.Usage?.OutputTokenCount} out");
```

```bash
dotnet run hello.cs
```

> The `#:property PublishAot=false` line matters: file-based apps default to Native AOT settings, which turn off the reflection-based JSON that OllamaSharp uses. Without it you get *"Reflection-based serialization has been disabled"*. (Found while testing this course.)

**Predict first:** before you run it, write down how many output tokens you expect for one sentence. Then compare. (If the number surprises you, good: Module 01 explains it.)

## 3. Repo tour (≈ 15 min)

```
README.md          start here
AGENTS.md          instructions for AI coding agents (and a good summary for humans)
CAPSTONE.md        the gateway's architecture and interfaces (Courses 2 and 3 rely on it)
course/            lessons (this file), quizzes, flashcards, study plan, diagnostic
capstone/          the AI gateway you build: src/ (app), evals/, tests/ (the graders)
solutions/         reference solutions per step — look only after a real attempt
python/            optional Python versions of three labs (Extension E2)
tools/lab.cs       the lab runner: doctor, check, progress, live, reference
site/              builds the reading material as a static website (for your phone)
```

How every lab works:

1. The module text explains the concept and points to a **worked example** already in the capstone.
2. You open the files with `// TODO LAB NN.N` and replace the `throw new NotImplementedException(...)` (or the unsafe placeholder) with real code. The doc comment above each TODO is the spec.
3. `dotnet run tools/lab.cs -- check NN.N` runs that step's tests in seconds, offline, with fake models. Green = done.
4. Optional: `dotnet run tools/lab.cs -- live` runs your code against the real local model.
5. Do the labs **in order**. Some later tests call the gateway end to end, so they also need the earlier labs (for example, Module 06's cache test sends a real `/v1/chat` request, which needs Lab 02).

Run `dotnet run tools/lab.cs -- progress` now: everything is `todo`. That table is your progress bar.

## 4. Plan your weeks (≈ 15 min) — do not skip

Open [`course/study-plan.md`](../../study-plan.md). Pick the fast track (2–3 h on most weekdays, ~4 weeks) or the standard track (5–8 h/week, ~10 weeks). Then write **if-then plans** in your calendar, for example:

- *"If it is Monday, Tuesday or Thursday at 19:30, then I open the next step in `lab progress` and work until it is green."*
- *"If I miss a session, then I do the 15-minute flashcard review instead and continue next session."*

If-then plans like these roughly double the follow-through of a simple intention (d = 0.65 across 94 studies; [research L15](../../../research/report.md#11-findings-ranked-by-strength-of-evidence)).

Set up spaced review: install [Anki](https://apps.ankiweb.net/) (free on desktop and Android), turn on **FSRS** in the deck options, and import `course/flashcards/deck.tsv` (or `deck.es.tsv` for Spanish) with File → Import. Then open Browse, select all the new cards, and **Suspend** them. At the end of each module, unsuspend that module's cards (search `tag:m01`, `tag:m02`, …), so you only review what you've learned. Or use the flashcards page of the course website.

## 5. Point your AI coding agent at the repo (≈ 10 min)

Read [`AGENTS.md`](../../../AGENTS.md). Agents such as Claude Code, Copilot or Cursor read it automatically. It tells them the build and test commands, the conventions, and what they must not touch (solutions, graders, secrets).

**Rule for this course:** you write the lab code yourself. An agent that writes your lab for you defeats the purpose: you would learn to *accept* code, not to *write and judge* it. Use agents for the **agent drills** at the end of each module. They practise the skill that pays: directing an agent precisely and reviewing what it produces (Module 11 assesses it).

**Agent drill 00:** ask your agent: *"Read AGENTS.md and CAPSTONE.md. In 5 bullet points, explain the request pipeline of the gateway, citing file paths."* Then check every file path it cites exists and every claim is true. Note one thing it got wrong or vague: agents summarize confidently.

## Retrieval check

Answer these from memory, *then* open the answers.

1. What command tells you whether your setup works?
2. Where does the code for a lab step live, and how do you know you are done?
3. Why does the course ask you not to let an agent write the lab code?

<details><summary>Answers</summary>

1. `dotnet run tools/lab.cs -- doctor`.
2. In the capstone, at `// TODO LAB NN.N` markers; you are done when `dotnet run tools/lab.cs -- check NN.N` is green.
3. Writing it yourself is what builds the skill (retrieval and generation, not recognition). Agents are practised separately in drills, with review as the graded skill.
</details>
