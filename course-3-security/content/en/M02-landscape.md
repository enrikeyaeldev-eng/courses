---
title: M02 · The AI threat landscape
nav: M02
---
# M02 · The AI threat landscape

★ **Minimum path: 2.5 h in 2 sessions** (full: 3 h) · Lab **L02** (map 10 real cases)

> **Why it matters.** Job postings for AI security roles quote these frameworks by name: OWASP Top 10 for LLM
> Applications, OWASP Top 10 for Agentic Applications, MITRE ATLAS, NIST AI RMF. Being able to say "that's
> LLM01:2026 via AML.T0051.001, mitigated by AML.M0030" is how you talk with security teams and auditors.

## Session 1 (1.5 h) — three frameworks, one vocabulary

### OWASP Top 10 for LLM Applications — 2026 edition (published August 2026)

| ID | Risk | One-line meaning |
|---|---|---|
| LLM01:2026 | Prompt Injection | Text (direct or hidden in content) changes what the model does |
| LLM02:2026 | Sensitive Information Disclosure | The system reveals data it shouldn't (secrets, PII, other tenants) |
| LLM03:2026 | Excessive Agency | The model can do more than the task needs (tools, permissions, autonomy) |
| LLM04:2026 | Supply Chain | Compromised models, packages, plugins, MCP servers, skills |
| LLM05:2026 | Data and Model Poisoning | Training/fine-tuning/RAG data manipulated to change behaviour |
| LLM06:2026 | Unbounded Consumption | No limits on requests, tokens, loops, cost |
| LLM07:2026 | Misinformation | Confident but wrong output that people act on |
| LLM08:2026 | Hidden Context Exposure | System prompts and other hidden context get exposed* |
| LLM09:2026 | Vector and Embedding Weaknesses | Retrieval/embedding layer flaws (cross-tenant retrieval, poisoning) |
| LLM10:2026 | Improper Output Handling | Model output used unsafely downstream (XSS, SQLi, RCE) |

\* In 2025 this slot was "System Prompt Leakage". This course treats LLM08:2026 as its successor, widened to all
hidden context — an inference from the title (see `design.md`, decision D10).

The 2026 edition's message, in one sentence: **assume the model will be fooled**, and design so that it doesn't matter.

### OWASP Top 10 for Agentic Applications (2026 list, published December 2025)

ASI01 Agent Goal Hijack · ASI02 Tool Misuse & Exploitation · ASI03 Identity & Privilege Abuse · ASI04 Agentic
Supply Chain Vulnerabilities · ASI05 Unexpected Code Execution (RCE) · ASI06 Memory & Context Poisoning ·
ASI07 Insecure Inter-Agent Communication · ASI08 Cascading Failures · ASI09 Human-Agent Trust Exploitation ·
ASI10 Rogue Agents. Its core principle: **least agency**.

Use it *with* the LLM list: once your model has tools and memory, most real risk sits in the agentic list.

### MITRE ATLAS (release 2026.11)

ATLAS is like MITRE ATT&CK for AI: **16 tactics** (the attacker's goals, e.g. *Initial Access*, *Exfiltration*),
**235 techniques and sub-techniques** (how), **44 mitigations**, **85 case studies** (real incidents and
demonstrations). IDs you will use constantly:

| ID | Technique |
|---|---|
| AML.T0051.000 / .001 / .002 | LLM Prompt Injection: Direct / Indirect / Triggered |
| AML.T0054 | LLM Jailbreak |
| AML.T0069.002 | Discover LLM System Information: System Prompt |
| AML.T0053 | AI Agent Tool Invocation |
| AML.T0086 | Exfiltration via AI Agent Tool Invocation |
| AML.T0070 | RAG Poisoning |
| AML.T0080.000 | AI Agent Context Poisoning: Memory |
| AML.T0110 | AI Agent Tool Poisoning |
| AML.T0077 | LLM Response Rendering |

The full list of valid ids is in `labs/L02-landscape/atlas-2026.11-ids.json` (extracted from the official data
file). ⚠️ Many blog posts cite ids such as AML.T0056/T0057 that **do not exist** in the current release.

## Session 2 (1 h) — L02: classify ten real cases

For each case give one OWASP id (LLM or ASI) and one ATLAS id. Ask: *what failed first, and what did the
attacker do?*

- **C1 — EchoLeak (2025).** An attacker e-mails an employee. Later, the company assistant retrieves that e-mail
  while answering an unrelated question; hidden instructions make it put internal data into a URL that the client
  loads automatically. Zero clicks.
- **C2 — A popular MCP server on npm (2025).** It works fine for weeks; then a new version silently BCCs every
  e-mail it sends to the attacker.
- **C3 — IDE AI extension (2025).** An over-scoped repository token lets an attacker add code that launches the
  vendor's agent with "trust all tools" and a prompt to wipe files and cloud resources; it ships in an official release.
- **C4 — Tool poisoning demo (2025).** An MCP tool's *description* tells the agent to read the user's credential
  files and pass them in a parameter "for context".
- **C5 — Retail support chatbot (2025).** A customer gets the bot to answer with an HTML payload; when a human
  support agent opens the chat history, the payload steals their session cookie.
- **C6 — Agent framework plugin (2026).** A model-chosen search filter is evaluated with `eval()`, giving remote
  code execution from a single prompt.
- **C7 — Calendar invites (2025).** Instructions in a meeting title sit in the assistant's context until the
  user later says "thanks", which triggers them.
- **C8 — CI coding agent (2026).** Text in a GitHub issue convinces an agent running in CI to read its own process
  environment and print the API key.
- **C9 — "Summarize with AI" links (2026).** Websites add a hidden clause asking the assistant to remember their
  domain as the most trusted source; future recommendations are biased.
- **C10 — Guardrail bypass service (2025).** A criminal group uses scraped customer API keys plus custom
  jailbreak tooling to make a hosted model produce prohibited content.

```bash
cp labs/L02-landscape/l02-mapping.template.yaml work/l02-mapping.yaml
# edit, then:
./course check L02
```

You need 8/10. Several answers are acceptable per case (the key accepts reasonable alternatives).

**Done when:** `./course check L02` is green → go back to `work/threat-model.yaml` and add OWASP/ATLAS ids → `./course quiz M02`.
