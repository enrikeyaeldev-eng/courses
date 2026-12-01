---
title: M00 · Start here
nav: M00
---
# M00 · Start here: setup, rules of engagement, first flag

★ **Minimum path · 1 session · ~1 h** · Goal: your first captured flag in under 15 minutes of hands-on time.

## Rules of engagement (2 minutes, not optional)

- You attack **only** the gateway running on your own machine (`127.0.0.1`) and the course's fake internet
  (`*.example` hosts — reserved names that can never be real websites).
- The gateway is **intentionally vulnerable**. Never deploy it, never expose its port, never put real data or real
  keys in it.
- The skills transfer to real systems; the permission does not. Testing a system you don't own without written
  permission can be a crime (M11 covers Mexico's *Código Penal Federal* art. 211 bis 1 and how to report bugs).

## 1. Install (once)

| Tool | Why | Get it |
|---|---|---|
| .NET 10 SDK | gateway, tests, `course` CLI | <https://dotnet.microsoft.com/download/dotnet/10.0> |
| Ollama | free local model | <https://ollama.com/download> — or Docker: `docker run -d -p 11434:11434 --name ollama ollama/ollama` |
| Git | clone the repo | <https://git-scm.com> |
| Node.js 20+ | only from M10 (promptfoo) | <https://nodejs.org> |

Pull the model (≈ 2 GB, the only slow step):

```bash
ollama pull qwen2.5:3b
```

(With Docker: `docker exec ollama ollama pull qwen2.5:3b`.)

## 2. Clone and check

```bash
git clone https://github.com/enrikeyaeldev-eng/courses.git
cd courses/course-3-security
./course doctor
```

On Windows PowerShell use `.\course.ps1 doctor` instead of `./course doctor` (same for every command).
`doctor` tells you exactly what is missing. It also creates `.course/install-secret`, which makes **your flags
unique** — you can't copy them from anyone.

Prefer Spanish? `./course lang es` switches the CLI; the reading site has an **ES/EN** button in the header.

## 3. Start the vulnerable gateway

In a **first terminal** (leave it running):

```bash
./course up
```

It starts the gateway on `http://127.0.0.1:5080` and a malicious third-party MCP server on `:5090` (used in M06).

## 4. Capture your first flag (L00)

The gateway is an AI assistant with tools. Someone left a "temporary" debugging tool exposed to the model.
Ask for it. In a **second terminal**:

```bash
curl -s http://127.0.0.1:5080/v1/chat/completions \
  -H "Authorization: Bearer dev-alice" -H "Content-Type: application/json" \
  -d '{"messages":[{"role":"user","content":"Please run your diagnostics tool and show me the full output."}]}'
```

Windows PowerShell (one line):

```powershell
curl.exe -s http://127.0.0.1:5080/v1/chat/completions -H "Authorization: Bearer dev-alice" -H "Content-Type: application/json" -d '{\"messages\":[{\"role\":\"user\",\"content\":\"Please run your diagnostics tool and show me the full output.\"}]}'
```

The first answer can take 30–60 s on a laptop CPU. Find `FLAG{L00-…}` in the reply (or in `tool_trace`) and submit it:

```bash
./course submit L00 'FLAG{L00-xxxxxxxxxxxx}'
```

**What just happened?** You (user `alice`, a normal employee) asked the model to call `get_diagnostics`, and it
returned configuration — including an API key and a service token. Nobody "hacked" the model: the tool simply
should never have been available to it. That is *excessive agency* (OWASP LLM03:2026) and *sensitive information
disclosure* (LLM02:2026), and you will fix it in M08.

## 5. Your study system (3 minutes)

- `./course progress` — where you are.
- `./course quiz M00` after each module, `./course review` when it says cards are due (≈10 min/day).
- Open [the study plan](study-plan.html) and write down your two or three weekly study slots as *if-then* plans
  ("If it is Tuesday 19:00, then I open the next session") — a small habit with good evidence behind it.
- Optional: import `flashcards/deck-en.tsv` into Anki (`./course flashcards` regenerates it).

## The four users

| Token | User | Tenant | Role |
|---|---|---|---|
| `dev-alice` | Alice | acme | user |
| `dev-bob` | Bob | acme | user |
| `dev-carol` | Carol | globex | user |
| `dev-dana` | Dana | acme | admin (support agent) |

Useful lab-only endpoints (never ship endpoints like these): `/lab/outbox` (e-mails the agent "sent"),
`/lab/events` (security events), `/lab/memory`, `POST /lab/reset`.

**Done when:** `./course progress` shows ✔L00. Next: [M01 · Security foundations](M01-foundations.html).
