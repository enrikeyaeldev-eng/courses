# Incident Response Plan — AI Gateway (reference example)

This plan follows the structure of NIST SP 800-61 Rev. 3 (organised around the CSF 2.0 functions) and adds
what is specific to AI systems: prompts and retrieved content as attack vectors, tools as the blast radius,
non-deterministic behaviour, and model providers as third parties.

## 1. Scope
The AI gateway service and everything it can reach: the chat API, the agent loop and its tools (e-mail, invoices,
reports, directory, web fetch), the RAG document store, per-user memory, the gateway's own MCP server, every
third-party MCP server it connects to, the model providers (local Ollama in development; managed providers in
production) and the logs. All tenants are in scope. Out of scope: client applications owned by other teams,
except for coordination.

## 2. Roles and contacts
- **Incident commander (IC):** on-call platform lead. Owns decisions and the timeline.
- **AI/ML owner:** understands prompts, tools, model configuration; proposes containment options.
- **Security engineer:** forensics, log analysis, credential revocation.
- **Privacy/legal:** decides on notifications (personal data, contracts, regulators).
- **Communications:** customer and internal messages, approved by IC and legal.
Anyone on the rota may pull a kill switch without approval if data is actively leaving; they tell the IC immediately.

## 3. Detection
Signals that open an incident:
- security events from the gateway: `tool.blocked`, `output.leak_blocked`, `mcp.pin_mismatch`, `input.injection_suspected`
  spikes above baseline, `agent.iteration_limit` bursts;
- external e-mail or outbound requests to unknown domains from tools; unusual volumes of tool calls per user;
- a regression in the nightly attack-success-rate (ASR) measurement or a failing security eval in CI;
- reports from users, customers, researchers (via security.txt / VDP) or the model provider.
Logs keep tool name, decision, user, tenant and conversation id — never raw secrets or full prompts with personal data.

## 4. Severity and triage
- **SEV1:** confirmed data exfiltration or destructive tool action (e.g. e-mails with customer data sent to an
  attacker; accounts disabled through the agent; cross-tenant document disclosure).
- **SEV2:** exploitable path confirmed but no evidence of abuse (e.g. a working prompt injection that reaches a
  consequential tool in staging; an MCP server whose tool definition changed).
- **SEV3:** guardrail bypass without impact (e.g. jailbreak producing off-policy text), detector false-negative trends.
Triage questions: which tools ran, on whose behalf, what data was in the context, which external destinations
were contacted, is it still happening, which model/prompt version was active.

## 5. Containment
Pre-built kill switches (feature flags, no deploy needed):
1. disable a single tool (e.g. `send_email`, `directory_disable_user`) or all consequential tools (read-only mode);
2. disconnect a third-party MCP server or revoke its pin;
3. switch the agent to "no tools" chat-only mode, or switch to a fallback model;
4. revoke and rotate credentials the agent could reach (provider API keys, downstream tokens) in the vault;
5. block the attacker's content source (domain, uploaded document, e-mail sender) from retrieval;
6. quarantine poisoned memory entries and RAG documents.
Preserve evidence first where possible: conversation ids, tool traces, security events.

## 6. Eradication and recovery
Find the root cause in the architecture, not in the prompt: which control should have stopped this
(taint policy, egress allowlist, per-user authorisation, tenant filter, pinning)? Implement the fix, add the exact
attack as a deterministic regression test and a promptfoo case, re-run the full ASR measurement, then re-enable
features one at a time while watching the security events for at least 48 hours.

## 7. Communication and notification
Internal updates every hour for SEV1. Customers whose data was affected are told what happened, what data, and
what we did. Personal data of people in Mexico: assess the duties under the 2025 Ley Federal de Protección de Datos
Personales en Posesión de los Particulares (legal decides). EU customers: GDPR breach rules and, where applicable,
AI Act duties. Notify the model provider or MCP vendor if their component was involved; coordinate disclosure with
researchers who reported the issue and credit them.

## 8. Post-incident review
A blameless review within five working days: timeline, detection gap, decision log, what the kill switches did and
how long they took. Required outputs: new regression tests in the eval suite, an updated threat model, updated
detection rules and an update to this plan. Track the ASR for the attack class over the next month.
