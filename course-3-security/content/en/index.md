---
title: Securing AI Systems — Course 3
nav: Home
---
# Securing AI Systems

**Attack your own AI gateway, then secure it — and prove each fix with an automated test.**

Course 3 of 3 in the AI-gateway series (Course 1 builds the gateway, Course 2 deploys it, this course attacks and
secures it). You can take it on its own: the repo ships an **intentionally vulnerable** gateway that runs on your
laptop with a free local model.

## How every module works

1. **Why it matters** — a real 2025–2026 incident (from MITRE ATLAS).
2. **Concepts** — short, plain-language reading. Jargon is defined the first time it appears (and in the [glossary](glossary.md)).
3. **Attack** — capture a flag from the local gateway.
4. **Fix** — edit one or two named files until `./course check Lxx` is green.
5. **Measure** — `./course attack Lxx` shows how often the attack works against the live model, before and after.
6. **Remember** — `./course quiz Mxx` (5 minutes) and `./course review` on the following days.

Fast should mean *less waste*, not *less practice*: every session ends with something working and tested, and the
spaced review keeps it from fading.

## Paths

| Path | For | Hours | At 12–18 h/week |
|---|---|---|---|
| **Minimum path** (★ items only) | Fastest route to a verified capstone | **≈ 46 h** | **3–4 weeks** |
| Full path (★ + optional) | Everything, incl. garak/PyRIT and extra reading | ≈ 66 h | 4–5½ weeks |

Not sure what to skip? Run `./course diagnostic` (10 minutes).

| Module | Title | ★ Min. hours | Full hours |
|---|---|---|---|
| [M00](M00-start.md) | Start here: setup, rules, first flag | 1 | 1 |
| [M01](M01-foundations.md) | Security foundations for developers | 4 | 5 |
| [M02](M02-landscape.md) | The AI threat landscape (OWASP 2026, ATLAS) | 2.5 | 3 |
| [M03](M03-direct-injection.md) | Prompt injection I: direct, jailbreaks, hidden context | 3.5 | 4.5 |
| [M04](M04-indirect-injection.md) | Prompt injection II: indirect injection & exfiltration | 4.5 | 6 |
| [M05](M05-agent-tools.md) | Agents & tools: confused deputy, output handling, memory | 5 | 6 |
| [M06](M06-mcp.md) | MCP security | 4 | 5 |
| [M07](M07-data-protection.md) | Data protection: tenants, PII, logs | 3 | 4 |
| [M08](M08-identity-secrets.md) | Identity & secrets | 3 | 4 |
| [M09](M09-defenses.md) | Defences and how to measure them | 3.5 | 5 |
| [M10](M10-red-teaming.md) | Red teaming & security evals in CI | 4 | 7 |
| [M11](M11-governance.md) | Governance, incident response, disclosure, law | 2.5 | 4 |
| [M12](M12-capstone.md) | Capstone | 6 | 10.5 |
| | **Total** | **≈ 46** | **≈ 66** |

## Rules of engagement (read before any attack)

Every attack in this course targets **only your own local, intentionally vulnerable gateway** and the fake
`*.example` internet that ships with it. Testing systems you do not own or have written permission to test can
be a crime (in Mexico, e.g. *Código Penal Federal* art. 211 bis 1). Module M11 covers the law and responsible
disclosure.

**Never deploy the course gateway or its MCP server, never expose their ports beyond `127.0.0.1`, and never put real
data or credentials in them.** They are vulnerable on purpose.

[Start → M00](M00-start.md) · [Study plan](study-plan.md) · [Glossary](glossary.md) · [Using your own Course 1 gateway](own-gateway.md)
