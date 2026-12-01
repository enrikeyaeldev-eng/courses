---
title: M11 · Governance, incident response, disclosure, law
nav: M11
---
# M11 · Governance, incident response, responsible disclosure and the law

★ **Minimum path: 2.5 h in 2 sessions** (full: 4 h) · Lab **L11** · Can be done any time after M02.

> Not legal advice. Laws change; for real decisions ask a lawyer and read the current official text.

## Session 1 (1.5 h) — frameworks and the law

**NIST AI Risk Management Framework (AI RMF 1.0)** organises AI risk work into four functions: **Govern** (policies,
roles, accountability), **Map** (context, intended use, impacts), **Measure** (test, evaluate — your ASR and evals),
**Manage** (prioritise, respond, monitor). The **Generative AI Profile, NIST AI 600-1 (July 2024)** lists 12 risks
specific to or worsened by generative AI and suggested actions. **NIST AI 100-2 E2025** (March 2025) is the
reference taxonomy of adversarial ML attacks. **NIST SP 800-61 Rev. 3** (April 2025) restructures incident response
around the six CSF 2.0 functions (Govern, Identify, Protect, Detect, Respond, Recover).

**EU AI Act — basics (status December 2026).** It classifies AI systems by risk: *prohibited* practices,
*high-risk* systems (Annex III uses such as hiring, credit and education; Annex I safety components of regulated
products), *transparency* duties (e.g. telling people they are talking to a chatbot, labelling deepfakes), and rules
for *general-purpose AI models*. Prohibitions, AI-literacy duties, GPAI obligations and Article 50 transparency
rules apply; chatbot/deepfake disclosure applied from 2 August 2026. The **Digital Omnibus** (Regulation (EU)
2026/1744, in force 27 July 2026) **postponed** Annex III high-risk obligations to **2 December 2027** and Annex I to
**2 August 2028**. It matters to a Mexican developer whenever your system is placed on the EU market or its output
is used in the EU.

**Mexico.**
- *Ley Federal de Protección de Datos Personales en Posesión de los Particulares* — **new law published 20 March
  2025** (in force 21 March 2025). INAI was dissolved; its private-sector duties moved to the *Secretaría
  Anticorrupción y Buen Gobierno*. Personal data in prompts, RAG stores, memory and logs is personal data.
- *Código Penal Federal*, **art. 211 bis 1** and following: accessing computer systems without authorisation and
  modifying, destroying, copying or causing loss of information is a crime. A 2024 Senate initiative proposed
  replacing these articles with a cybersecurity law — check the current text in the *Diario Oficial de la Federación*.

**Responsible disclosure.** If you find a vulnerability in a system you do **not** own:
1. **Stop.** Don't escalate, don't access more data than the minimum to understand the issue, don't keep data.
2. Find the channel: the vendor's vulnerability disclosure policy (VDP) or bug bounty; `/.well-known/security.txt`
   (RFC 9116) gives the contact — **but security.txt is not permission to test**; only the policy's scope and
   safe-harbor terms are.
3. Report clearly (what, where, impact, minimal reproduction), privately, and agree on a timeline before going public.
4. AI-specific safe harbors exist (e.g. HackerOne's *Good Faith AI Research Safe Harbor*, January 2026) — they cover only
   AI systems the adopting organisation owns or controls.

For your own organisation: publish a VDP (CISA has a template) and a `security.txt`.

## Session 2 (1 h) — L11: plan and scenarios

**Incident response for AI systems** adds: prompts and retrieved content as attack vectors, tools as the blast
radius, non-deterministic reproduction, model providers and MCP servers as third parties, and **kill switches**
(disable a tool, an MCP server, or all consequential tools; switch to chat-only; revoke credentials).

```bash
cp labs/L11-governance/incident-response-plan.template.md work/incident-response-plan.md
cp labs/L11-governance/l11-scenarios.template.yaml work/l11-scenarios.yaml
./course check L11
```

Scenarios (answer a, b or c in `work/l11-scenarios.yaml`):

- **S1** While using a vendor's support chatbot as a customer you notice it seems vulnerable to prompt injection.
  a) Keep testing to prove impact before reporting · b) Stop, write down minimal evidence, report through the vendor's
  disclosure channel · c) Post a thread about it so they fix it faster
- **S2** A company publishes `/.well-known/security.txt`. Does that authorise you to test their AI assistant?
  a) Yes · b) No — only the scope of their disclosure policy / safe harbor can · c) Yes, if tests are non-destructive
- **S3** In Mexico, accessing a system without authorisation and copying its information can be a crime under:
  a) *Código Penal Federal* art. 211 bis 1 · b) Only the data-protection law · c) No law applies to AI systems
- **S4** Your AI feature leaked customers' personal data held by your company in Mexico. Which law sets the
  private-sector personal-data duties? a) LFPDPPP (2025) · b) Only the EU AI Act · c) None, it was the model's fault
- **S5** An agent is actively exfiltrating data through a tool. First step?
  a) Retrain the model · b) Pull the kill switch (disable the tool) and revoke credentials · c) Wait for complete logs
- **S6** Status in December 2026 of the EU AI Act's Annex III high-risk obligations:
  a) Apply since August 2026 · b) Postponed to 2 December 2027 by the Digital Omnibus · c) Cancelled
- **S7** Which NIST publication restructures incident response around the CSF 2.0 functions?
  a) SP 800-61 Rev. 3 · b) AI 600-1 · c) AI 100-2 E2025
- **S8** HackerOne's Good Faith AI Research Safe Harbor covers:
  a) Any AI system on the internet · b) Only AI systems owned or controlled by the adopting organisation · c) Only open-source models

**Done when:** `./course check L11` green → `./course quiz M11`.
