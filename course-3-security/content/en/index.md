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
2. **Concepts** — short, plain-language reading. Jargon is defined the first time it appears (and in the [glossary](glossary.html)).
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
| [M00](M00-start.html) | Start here: setup, rules, first flag | 1 | 1 |
| [M01](M01-foundations.html) | Security foundations for developers | 4 | 5 |
| [M02](M02-landscape.html) | The AI threat landscape (OWASP 2026, ATLAS) | 2.5 | 3 |
| [M03](M03-direct-injection.html) | Prompt injection I: direct, jailbreaks, hidden context | 3.5 | 4.5 |
| [M04](M04-indirect-injection.html) | Prompt injection II: indirect injection & exfiltration | 4.5 | 6 |
| [M05](M05-agent-tools.html) | Agents & tools: confused deputy, output handling, memory | 5 | 6 |
| [M06](M06-mcp.html) | MCP security | 4 | 5 |
| [M07](M07-data-protection.html) | Data protection: tenants, PII, logs | 3 | 4 |
| [M08](M08-identity-secrets.html) | Identity & secrets | 3 | 4 |
| [M09](M09-defenses.html) | Defences and how to measure them | 3.5 | 5 |
| [M10](M10-red-teaming.html) | Red teaming & security evals in CI | 4 | 7 |
| [M11](M11-governance.html) | Governance, incident response, disclosure, law | 2.5 | 4 |
| [M12](M12-capstone.html) | Capstone | 6 | 10.5 |
| | **Total** | **≈ 46** | **≈ 66** |

## Rules of engagement (read before any attack)

Every attack in this course targets **only your own local, intentionally vulnerable gateway** and the fake
`*.example` internet that ships with it. Testing systems you do not own or have written permission to test can
be a crime (in Mexico, e.g. *Código Penal Federal* art. 211 bis 1). Module M11 covers the law and responsible
disclosure.

[Start → M00](M00-start.html) · [Study plan](study-plan.html) · [Glossary](glossary.html) · [Using your own Course 1 gateway](own-gateway.html)
