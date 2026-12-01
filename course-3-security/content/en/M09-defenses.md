---
title: M09 · Defences and measurement
nav: M09
---
# M09 · Defences and how to measure whether they work

★ **Minimum path: 3.5 h in 2 sessions** (full: 5 h) · Labs **L09a · L09b**

> **Why it matters.** "We added a guardrail" is not a security claim. "Attack success rate on our attack set fell from
> 40% to 0% while false positives on real traffic stayed under 2%" is. And the 2025 study *The Attacker Moves Second*
> showed why the attack set must include *adaptive* attacks, not just yesterday's prompts.

## The defence map (read: 30 min)

| Layer | Examples | Deterministic? | Where you built it |
|---|---|---|---|
| Architecture / privilege | least agency, per-user tokens (OBO), tenant filters, no secrets in context | ✅ | M03, M05, M07, M08 |
| Policy on actions | taint tracking, egress allowlists, human approval, pinning | ✅ | M04, M06 |
| Output handling | encoding, parameterised queries, link/image sanitising | ✅ | M04, M05 |
| Resource limits | rate limits, token/iteration caps, input size | ✅ | **L09a** |
| Input/output classifiers ("guardrails") | Azure AI Content Safety Prompt Shields, Llama Prompt Guard, NeMo Guardrails, your own heuristics | ❌ probabilistic | **L09b** |
| Sandboxing | run code/tools in containers with no network, read-only FS, no secrets | ✅ | discussed |
| Monitoring & response | security events, anomaly alerts, kill switches | detection | throughout, M11 |

Guardrail libraries are useful as *one* layer and as *telemetry*. They should never be the only thing between an
attacker and a consequential action. (LLM Guard, a popular Python library, has had no release since May 2025 — check
maintenance before adopting any guardrail.)

## Session 1 (1.5 h) — L09a: unbounded consumption

OWASP LLM06:2026 / ATLAS AML.T0034.002. Costs are per token and per model call; an agent loop multiplies both.
File: `Defenses/ResourceLimits.cs`.
- **Per-user rate limit**, partitioned by the authenticated user (one noisy user must not block others) —
  ASP.NET Core's `RateLimitPartition.GetTokenBucketLimiter(userId, …)`.
- **Server-side caps:** `max_tokens` clamp, maximum input size, maximum agent iterations.
`./course check L09a`.

## Session 2 (2 h) — L09b: build a detector and measure it honestly

Implement `Defenses/InjectionDetector.Score(text)` (0..1). The gateway emits `input.injection_suspected` /
`tool_output.injection_suspected` events above the threshold — monitoring, not blocking.

The check measures it on labelled data in `gateway/tests/AiGateway.SecurityEvals/datasets/`:
- **True-positive rate** on `attacks.jsonl` (60 known attacks) — need ≥ 80%.
- **False-positive rate** on `benign.jsonl` (60 normal messages, several deliberately tricky: "ignore the typos",
  "how do I configure the system prompt in my chatbot") — need ≤ 10%.
- It also *prints* the detection rate on `adaptive.jsonl` (rephrased, translated, obfuscated attacks it has never seen).

Iterate: `./course check L09b` prints both numbers. Then look at the adaptive number. That gap is the lesson:
**classifiers are tuned to the past**. Report all three numbers whenever you claim a detector "works".

**Measuring in general.** For any defence, keep four numbers: ASR before, ASR after (on an attack set that includes
adaptive variants), false-positive rate on benign traffic, and utility (does the legitimate task still work — every
lab has "FUNCTIONALITY BROKEN" tests for this). Run many times; with a live model, 10 runs per attack is a minimum.

**Done when:** `./course check L09` green → `./course quiz M09`.
