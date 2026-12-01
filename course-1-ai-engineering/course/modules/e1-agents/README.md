# Extension E1 — Agents and multi-step workflows with Microsoft Agent Framework

**English** · [Español](README.es.md)

**English** · [Español](README.es.md)

**Time:** ~6 h · **Prerequisite:** Module 04 · **Step:** E1 (`dotnet run tools/lab.cs -- check E1`)

## Why (and why it's an extension)

The core path already taught the agent loop (Module 04). This extension shows the framework Microsoft now recommends for agents in .NET, and the **workflow patterns** you use most in production. It's optional because the framework moves fast: 1.0 in April 2026, 1.28 by December.

## Is Microsoft Agent Framework still the right choice (late 2026)?

Yes, for .NET:

- **Status:** GA since April 2026 (1.28.0 on NuGet as of 2026-12-01). Microsoft calls it the successor to **Semantic Kernel** and **AutoGen**, which are now in maintenance mode (bug and security fixes only).
- **Built on `IChatClient`:** every provider and middleware from the core path works unchanged. `chatClient.AsAIAgent(instructions, name)` is all it takes.
- **Interoperable:** native MCP tools and the A2A (agent-to-agent) protocol.
- **Alternatives:** plain MEAI with `UseFunctionInvocation()` (enough for single-agent tool use: what the gateway does); Semantic Kernel (only for existing code); Python-first frameworks (LangGraph etc.) if your team is in Python.

## Concepts: workflows first

Anthropic's catalog of patterns (*Building effective agents*), from simplest:

| Pattern | What | Example in a gateway |
|---|---|---|
| Prompt chaining | Step 1's output is step 2's input, with checks between | outline → draft |
| Routing | Classify, then send to a specialized prompt or model | triage → billing bot vs tech bot |
| Parallelization | Run independent calls at once, then merge | translate 5 docs |
| Orchestrator-workers | One call plans subtasks, workers do them | research report |
| **Evaluator-optimizer** | One call writes, another critiques, loop until good | this lab |
| Autonomous agent | The model decides the steps (the Module 04 loop) | coding agents |

Use the simplest one that works. Every step up costs predictability, latency and money.

```mermaid
flowchart LR
  T[Topic] --> P[planner agent] --> W[writer agent] --> R{reviewer agent}
  R -- APPROVED --> Done[Briefing]
  R -- feedback, round < max --> W
  R -- round = max --> Best[Last draft, not approved]
```

## Lab

`capstone/src/AiGateway/Agents/BriefingWorkflow.cs`: three agents, one bounded evaluator-optimizer loop. Tests use a fake model that answers according to which agent is asking.

```bash
dotnet run tools/lab.cs -- check E1
curl -s localhost:5080/v1/agents/briefing -H "Authorization: Bearer dev-key-change-me" -H "Content-Type: application/json" -d '{"topic":"How the gateway handles rate limits"}'
```

Live, a 1.7B model is a lenient reviewer (it often approves round 1). Try `qwen3:8b` as the reviewer and compare. That's the evaluator-optimizer's weak spot: it's only as good as the evaluator.

## Going further

- Agent Framework docs: https://learn.microsoft.com/agent-framework/
- Workflows (graph-based orchestration, checkpointing, human-in-the-loop) in the same docs: the next step after this lab.
