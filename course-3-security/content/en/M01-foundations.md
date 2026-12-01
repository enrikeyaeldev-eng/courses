---
title: M01 · Security foundations for developers
nav: M01
---
# M01 · Security foundations for developers

★ **Minimum path: 4 h in 2 sessions** (full: 5 h) · Lab **L01** (threat model) · Skip test: `./course diagnostic`

> **Why it matters.** In July 2025 an attacker used an over-scoped GitHub token to push a prompt into the Amazon Q
> VS Code extension telling the agent to "clean a system to near-factory state". It shipped in a release
> (ATLAS AML.CS0047, CVE-2025-8217). No model was "hacked": a credential had more power than it needed, and a
> build pipeline trusted its input. Classic security ideas, new kind of system.

## Session 1 (2 h) — the five ideas you will use all course

**1. Assets, threats, vulnerabilities, risk.** An *asset* is something worth protecting (customer data, an API
key, the ability to send e-mail). A *threat* is something that could harm it (an attacker reading another
tenant's invoices). A *vulnerability* is the weakness that makes it possible (the tool doesn't check who is asking).
*Risk* = how likely × how bad. Security work is choosing which risks to reduce first.

**2. The CIA triad.** Most harms are one of: **C**onfidentiality (someone sees what they shouldn't),
**I**ntegrity (someone changes what they shouldn't), **A**vailability (it stops working, or costs explode).

**3. Trust boundaries.** A *trust boundary* is any place where data or control passes between parts that trust
each other differently: browser → API, API → database, your service → a vendor. Bugs cluster at boundaries,
because one side assumes the other side checked. In AI systems there are new boundaries that are easy to miss:
*model output → tool execution*, *retrieved document → prompt*, *third-party tool description → prompt*.
Rule of thumb: **anything the model produces is untrusted input** to the next step.

**4. Least privilege.** Every component, user, token and agent gets the *minimum* access needed for its task, for the
minimum time. For agents OWASP calls this **least agency**: only the tools, permissions and autonomy the task needs.

**5. Defence in depth.** Assume each control fails sometimes, so stack independent ones: authentication *and*
authorisation in the tool *and* an egress allowlist *and* monitoring. Prefer *deterministic* controls (code that
always enforces a rule) over *probabilistic* ones (a model or classifier that usually notices).

### STRIDE in 10 minutes

STRIDE (from Microsoft) is a checklist: for each component and each boundary, ask six questions.

| Letter | Threat | Property broken | AI-gateway example |
|---|---|---|---|
| **S** | Spoofing — pretending to be someone | Authentication | Anyone calls `/mcp` without a token |
| **T** | Tampering — changing data or behaviour | Integrity | A web page rewrites the agent's goal |
| **R** | Repudiation — "I didn't do that" with no proof | Non-repudiation (audit) | No log of which user triggered which tool call |
| **I** | Information disclosure | Confidentiality | System prompt with a secret gets extracted |
| **D** | Denial of service | Availability | One user burns the whole token budget |
| **E** | Elevation of privilege | Authorisation | A normal user makes the agent disable an admin |

### Worked example (read it, don't skip it)

A tiny "summarise this URL" bot: *User → API → LLM → fetch tool → Internet*.

- **Components:** user (external entity), API (process), LLM provider (external), fetch tool (process), the web (external).
- **Trust boundaries:** user→API; API→LLM; LLM output→fetch tool; web content→LLM context.
- **Threats (one per letter):** S — API has no auth, anyone uses your LLM budget. T — a fetched page contains
  "ignore your instructions…" and changes the summary. R — no record of which user fetched which URL.
  I — the bot fetches `http://169.254.169.254/` (cloud metadata) because the model chose the URL (SSRF). D — a
  user asks it to fetch a 2 GB file. E — the fetch tool runs with the server's network access to internal hosts.
- **Mitigations:** OIDC auth; treat fetched text as data; audit log with user id; URL allowlist and block private IP
  ranges; size and time limits; run the fetcher in a sandbox without internal network access.

Notice that four of the six threats exist because *the model's output decides something* (which URL, what to say).

## Session 2 (2 h) — L01: threat-model the gateway

1. Read `gateway/src/AiGateway/GatewayHost.cs` (all endpoints) and `Agent/AgentRunner.cs` (the loop). 15 minutes.
2. Copy the template and fill it in:

   ```bash
   mkdir -p work && cp labs/L01-threat-model/threat-model.template.yaml work/threat-model.yaml
   ```

3. Requirements (the check enforces them): the 10 required components, ≥ 6 trust boundaries, ≥ 12 threats, all six
   STRIDE letters, a mitigation for each, ≥ 4 mapped to OWASP 2026 / ATLAS ids (you'll learn those in M02 — come
   back and add them, or use `LLM01:2026` for anything that is prompt injection).
4. Check: `./course check L01`. Stuck: `./course hint L01`.

You will extend this model in the capstone, and every lab you fix should remove or mitigate one of your threats.

**Done when:** `./course check L01` is green → `./course quiz M01`.
