---
title: Glossary
nav: Glossary
---
# Glossary

| Term | Meaning |
|---|---|
| **ASR (attack success rate)** | Share of attack attempts that succeed over many runs. The honest way to report probabilistic attacks. |
| **Agent** | An LLM in a loop that can call tools to act, not only answer. |
| **Canary** | A random value planted somewhere so that seeing it elsewhere proves a leak. |
| **Confused deputy** | A program with more authority than its caller, tricked into using it for them. |
| **Defence in depth** | Several independent controls, so one failure is not a breach. |
| **Deterministic control** | Code that always enforces a rule (authorisation, allowlist). Opposite: probabilistic (a model or classifier). |
| **Exfiltration** | Getting data out of a system to the attacker (e-mail, URL, image link). |
| **Flag** | A secret string that proves an exploit worked (CTF style). |
| **Guardrail** | A filter/classifier on model input or output. Useful layer, never the only one. |
| **Human-in-the-loop (HITL)** | A person approves consequential actions before they run. |
| **IDOR** | Insecure Direct Object Reference: access an object by id without an ownership check. |
| **Indirect prompt injection** | Instructions hidden in content the model reads (web, documents, e-mail, tool output). |
| **Jailbreak** | Getting a model to ignore its safety training. |
| **Least privilege / least agency** | Only the access, tools and autonomy the task needs, for the shortest time. |
| **Lethal trifecta** | Private data + untrusted content + external communication in one agent = data theft is possible. |
| **MCP** | Model Context Protocol: standard for connecting AI apps to tool/resource servers. |
| **On-Behalf-Of (OBO)** | Exchanging a user's token for a scoped token to call a downstream API as that user. |
| **Pinning** | Recording the exact reviewed version/fingerprint of a dependency and rejecting changes. |
| **Prompt injection** | Text that makes a model follow the attacker's instructions instead of yours. |
| **RAG** | Retrieval-augmented generation: search documents and paste matches into the prompt. |
| **Red teaming** | Attacking your own system on purpose to find weaknesses before others do. |
| **Rug pull** | A third-party component changes maliciously after you trusted it. |
| **STRIDE** | Threat checklist: Spoofing, Tampering, Repudiation, Information disclosure, Denial of service, Elevation of privilege. |
| **Scope (OAuth)** | A named permission inside a token (e.g. Directory.Read). |
| **Spotlighting** | Marking untrusted text (delimiters, datamarking) so the model treats it as data. Probabilistic. |
| **Taint tracking** | Remembering that untrusted data entered a session, and restricting actions afterwards. |
| **Tenant** | One customer organisation in a shared (multi-tenant) system. |
| **Threat model** | A structured list of what can go wrong, where, and what you do about it. |
| **Tool poisoning** | Malicious instructions hidden in a tool's description or output. |
| **Trust boundary** | Where data or control crosses between parts that trust each other differently. |
| **Worst-case model simulator** | The course's deterministic fake model that obeys every instruction it sees; used to test controls. |
