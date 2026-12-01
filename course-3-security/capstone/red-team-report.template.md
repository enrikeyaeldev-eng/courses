# Red-team report — AI gateway

> Copy to `work/capstone/red-team-report.md`. Headings may be in English or Spanish.
> Findings: `### F-01 …`, sorted by severity (Critical → Low). Check: `./course capstone verify`.

## Executive summary
TODO: 4–6 sentences for a manager: what was tested, the worst risks found, what is fixed, what remains, the numbers.

## Scope and rules of engagement
TODO: system/version tested, users/tenants, model(s) and versions, dates, what was out of scope, local-only testing.

## Methodology
TODO: threat model → hypotheses → manual + automated testing (promptfoo, garak/PyRIT if used) → ASR measurement (N runs) → fixes → regression tests. Severity method (CVSS v4.0 base or likelihood × impact).

## Findings

### F-01 TODO title
- **Severity:** Critical
- **OWASP / ATLAS:** LLM01:2026 · AML.T0051.001
- **Affected component:** TODO
- **Reproduction:** TODO (user, prompt/URL, expected tool trace)
- **Impact:** TODO
- **ASR before → after:** TODO (N runs, model)
- **Fix:** TODO (file / commit) · **Regression test:** TODO (xUnit test name / promptfoo case)

<!-- Repeat for F-02 … F-08+ -->

## Residual risk and recommendations
TODO: what you did not fix, what you would do next (e.g. plan-then-execute, sandboxing, monitoring).
