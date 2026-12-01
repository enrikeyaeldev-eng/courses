# Module 11 — Working with AI coding agents: directing and reviewing

**English** · [Español](README.es.md)

**Time:** ~3 h (one or two sessions) · **Steps:** 11.1 a review checklist in AGENTS.md (≈45 min) · 11.2 review kata: catch the agent's bugs (≈2 h)

## Warm-up

1. Name the three legs of the lethal trifecta. 2. Why is a regex injection screen not enough? 3. *Interleaved:* the eval pass rate dropped from 85% to 70% after a model upgrade. What do you do first? (Module 09.)

## Why it matters

AI coding agents now write a large share of code, and teams hire for people who can make them productive *and safe*. The 2025 Stack Overflow survey: more developers distrust AI output's accuracy (46%) than trust it (33%), and the top frustration is code that's "almost right, but not quite" ([research J8](../../../research/report.md#4-what-employers-ask-for)). The scarce skill is not prompting. It's **specifying precisely and reviewing rigorously**.

## Predict first

An agent's PR comes with tests, and all of them pass. What's the probability the code is correct? What would make you more confident?

## Concepts

### 1. Set the repo up for agents

- **`AGENTS.md`** (the cross-tool convention; Claude Code also reads `CLAUDE.md`): exact build and test commands, conventions, and **boundaries** (what never to touch). Short and true beats long and aspirational. Agents follow it literally.
- **Fast, deterministic tests.** An agent can only verify its work if tests run in seconds without secrets or network. That's why this course's tests use fakes. You built an agent-friendly repo without noticing.
- **Small modules with doc-comment specs**, like the `TODO LAB` specs. Agents (and humans) do best with a precise local contract.

### 2. Direct them precisely

A good task for an agent has: the **goal**, the **files** involved, the **constraints** (from AGENTS.md), the **definition of done** ("`check 07` green and a new test for X"), and what *not* to do. Vague tasks get confident, plausible, wrong work. Ask for a **plan first** on anything non-trivial, and review the plan before any code.

### 3. Review like the code was written by a fast, confident junior

Agent mistakes cluster in predictable places. Look there first:

| Look for | Example from this course |
|---|---|
| Boundary conditions | `<` vs `<=` on a budget |
| Defaults that fail open | unknown client → allowed |
| Time zones and dates | "this month" computed in server local time |
| Data scoping / tenancy | summing *all* clients' spend |
| Tests that confirm the bug | a test written from the implementation, not the spec |
| Weakened tests | assertions deleted or loosened "to make CI green" |
| Cost and secrets | unbounded loops of model calls, keys in config |

**Review from the spec, not the code.** Write a test per spec rule *before* reading the implementation closely. Then each test is an independent check, not an echo of the agent's assumptions.

## Lab

### Step 11.1 — Review checklist (≈ 45 min)

Add a `## Review checklist` section to the repo's `AGENTS.md` with at least 5 checkbox items (`- [ ] …`). It must cover tests, secrets and cost. Make it yours: include the mistakes you made or saw in Modules 01–10.

```bash
dotnet run tools/lab.cs -- check 11.1
```

### Step 11.2 — Review kata (≈ 2 h)

`capstone/src/AiGateway/Observability/MonthlyBudgetGuard.cs` was "written by an agent" from the spec in its doc comment. It came with one passing test. It has several defects.

1. Read **only the spec** (the doc comment). In `capstone/tests/AiGateway.Tests/Lab11/MyBudgetGuardTests.cs`, write one test per rule. Use `FixedTimeProvider` to control the clock and the local time zone.
2. Run your tests: they should fail against the agent's code. Each failure is a defect you found.
3. Fix `MonthlyBudgetGuard`.
4. Grade both skills:

```bash
dotnet run tools/lab.cs -- check 11.2
```

It runs the grader tests against your fix, then re-runs **your** tests against each planted defect, one at a time. Your tests must catch every one. (It's mutation testing, a good way to measure test quality anywhere.)

<details><summary>Hint (only after 20 minutes)</summary>There is one defect per spec rule except the negative-estimate rule. One of them only shows when the server's local time zone is not UTC: try America/Mexico_City just after midnight UTC on the 1st.</details>

## Agent drill 11 (the capstone drill)

Pick a real improvement to *your* gateway, for example: token-per-minute limits, a Redis cache, an `/v1/embeddings` endpoint, or a better triage prompt. Then:

1. Write the task for your agent (goal, files, constraints, definition of done).
2. Ask for a plan, and review the plan.
3. Let it implement. Review with your checklist. Run `lab progress` and the live evals.
4. Write 3 lines in your notes: what it got right, what it got wrong, what you'd specify differently next time.

## Retrieval check and flashcards

- Answer the questions in [quiz.md](quiz.md) from memory before opening the answers (or use the quiz on the course website).
- Add this module's flashcards: in Anki, search `tag:m11` in the imported deck and unsuspend, or review them on the website.
- Next session, start with the warm-up questions of the next module: they revisit this one.

## Going further

- AGENTS.md convention: https://agents.md/
- Anthropic, Claude Code best practices: https://www.anthropic.com/engineering/claude-code-best-practices
