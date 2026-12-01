# AGENTS.md — instructions for AI coding agents

This file tells AI coding agents (Claude Code, GitHub Copilot agent, Cursor, Codex…) how to work in this repository.
Humans: read it too. It is the shortest accurate description of how the repo works.

## What this repo is

A self-paced course. `capstone/` is an ASP.NET Core (.NET 10) AI gateway that the learner builds by completing
`TODO LAB` markers. `course/` holds the lessons. `solutions/` holds reference solutions.

## Commands

Run every command from this folder (`course-1-ai-engineering/`). The repository holds several courses side by side; this one never touches files outside its folder.


- Build: `dotnet build capstone/AiGateway.slnx`
- All tests (offline, fake models, ~1 min): `dotnet test capstone/AiGateway.slnx`
- One lab: `dotnet run tools/lab.cs -- check 06` (or `dotnet test capstone/AiGateway.slnx --filter Lab=06`)
- One step: `dotnet run tools/lab.cs -- check 06.2`
- Live checks against local Ollama (slow): `dotnet run tools/lab.cs -- live`
- Run the gateway: `dotnet run --project capstone/src/AiGateway` → http://localhost:5080
- Python labs: `cd python && python -m pytest`
- Course website: `cd site && npm run build`

## Conventions

- C# 14 / .NET 10, nullable enabled, file-scoped namespaces, primary constructors where they help.
- All package versions live in `capstone/Directory.Packages.props`. Never put a version in a `.csproj`.
- Everything model-related goes through `IChatClient` / `IEmbeddingGenerator` (Microsoft.Extensions.AI). Never call a vendor SDK from an endpoint.
- Configuration comes from the `Gateway` section and can be overridden with environment variables (`Gateway__Providers__local__Model=...`).
- Tests use fakes (`ScriptedChatClient`, `HashingEmbeddingGenerator`). Grading tests must never call a real model. Live tests carry `[Trait("Category","Live")]`.
- Every test class has `[Trait("Lab","NN")]` and `[Trait("Step","NN.N")]`.

## Boundaries

- Do not edit anything under `solutions/`, `tools/grading/` or the grading tests in `capstone/tests/**/Lab*/` unless the human explicitly asks.
- Do not add secrets to any file. API keys come from environment variables or `dotnet user-secrets`.
- Do not add paid services to the default configuration. Anything that costs money must be opt-in and labelled with an estimate.
- Do not edit files outside `course-1-ai-engineering/` (other courses live next to it).
- Do not include any real company names, internal URLs or customer data.
- Ask before adding a new NuGet or npm dependency.

## Review checklist

Before accepting any change from an agent (or a human), check:

- [ ] It does what the task asked, and nothing else (no drive-by refactors or new features).
- [ ] The tests for it fail without the change and pass with it; no test was deleted, skipped or weakened.
- [ ] `dotnet test capstone/AiGateway.slnx` is green locally, not just "the agent said so".
- [ ] No secrets, keys or real customer data were added; config comes from environment variables.
- [ ] Cost: no new paid service, no unbounded loop of model calls, no larger default model without a reason.
- [ ] Security: model output is treated as untrusted; no new tool combines private data + untrusted content + external communication.
- [ ] Edge cases from the spec are handled (time zones, empty input, boundaries like "<= vs <", unknown clients).
- [ ] New dependencies were approved, and their versions are in Directory.Packages.props.
