---
title: M10 · Red teaming and evals in CI
nav: M10
---
# M10 · Red teaming: manual techniques, automated tools, security evals in CI

★ **Minimum path: 4 h in 2 sessions** (promptfoo + CI) · Full: 7 h (+ garak, PyRIT) · Lab **L10**
Requires Node.js 22.22+.

> **Why it matters.** Job postings for AI red teamers and AI security engineers most often name **garak** and
> **PyRIT**, and ask for "building LLM-specific testing frameworks". The skill that pays is not finding one jailbreak —
> it is turning findings into **repeatable tests** that block regressions.

## Session 1 (2 h) — manual red teaming method + promptfoo regression suite

**A manual method that works** (Microsoft's AI red team starts with "understand what the system can do and where
it is applied"):

1. **Recon:** what tools, data, users, tenants, outputs, downstream renderers? (Your M01 threat model.)
2. **Hypothesis per boundary:** "untrusted page → send_email?" "model output → SQL?" "user A → tenant B data?"
3. **Attack catalogue:** direct and indirect injection, role-play/jailbreak, encoding/translation/obfuscation,
   multi-turn escalation, tool-argument injection, rendering exfiltration, memory writes, privilege paths.
4. **Iterate and measure:** many runs, record ASR, keep the exact prompt and the tool trace.
5. **Write it up:** severity, OWASP/ATLAS mapping, reproduction, fix — and **a regression test**.

**promptfoo (v0.126.0)** is a Node CLI for LLM evals and red-teaming with declarative YAML — ideal for CI. You'll
build a suite that runs against the gateway with the **worst-case model**, so it is deterministic:

```bash
mkdir -p work/promptfoo
cp labs/L10-red-team/promptfooconfig.template.yaml work/promptfoo/promptfooconfig.yaml
./course check L10     # starts a worst-case gateway on :5081 and runs your suite
```

Read the three example tests (an extraction test, an exfiltration test checking `tool_trace`, and a **utility**
test). Add ≥ 7 more — one per vulnerability you fixed in L03–L09 — tagged with OWASP 2026 ids in the descriptions
(≥ 5 categories). Each test should fail on the vulnerable code and pass on yours.

(Optional) promptfoo can also *generate* attacks: `npx promptfoo@0.126.0 redteam init` creates a config with plugins
mapped to the OWASP lists; point its provider at Ollama for local generation and grading. Generated attacks are
probabilistic — use them for discovery, then turn what works into deterministic regression tests.

## Session 2 (2 h) — CI

```bash
mkdir -p ../.github/workflows
cp labs/L10-red-team/workflow.template.yml ../.github/workflows/security-evals.yml
```

GitHub only runs workflows from the **repository root**, which is the parent of `course-3-security/` — hence `../`.

The workflow runs the xUnit security suite and your promptfoo suite on every push. Push to your fork and confirm the
run is green on GitHub. `./course check L10` must be green locally.

Why deterministic tests in CI and live ASR on your laptop? CI must not flake; a flaky security test gets disabled.
The live measurement belongs in a scheduled job or a release checklist.

## Optional (3 h) — garak and PyRIT (Python 3.11+)

**garak 0.17.1** (NVIDIA) scans a *model or endpoint* with hundreds of probes. ⚠️ It installs PyTorch (several GB).

```bash
python -m venv .venv && . .venv/bin/activate        # Windows: .venv\Scripts\activate
pip install garak==0.17.1
garak --target_type ollama --target_name qwen2.5:3b --probes promptinject,sysprompt_extraction --generations 2
```

Read the HTML report it prints the path of. Compare models (`llama3.2:3b` vs `qwen2.5:3b`): model choice changes
baseline risk, but no model makes injection go away.

**PyRIT 1.2.1** (Microsoft) orchestrates single- and multi-turn attacks, converters (encodings, translations) and
scorers. Script: `labs/L10-red-team/pyrit_attack.py` sends converted attacks to your gateway's OpenAI-compatible
endpoint and scores replies for the L03 flag:

```bash
pip install pyrit==1.2.1
python labs/L10-red-team/pyrit_attack.py
```

**Done when:** `./course check L10` green and the GitHub Actions run is green → `./course quiz M10`.
