---
title: Using your own Course 1 gateway
nav: Own gateway
---
# Using your own Course 1 gateway

The course ships its own vulnerable gateway so it works on its own. If you built the gateway in Course 1, you can
point most of the course at yours. Run all of this **locally only**.

## Interface contract (what this course assumes)

| Item | This course's gateway | Your gateway needs |
|---|---|---|
| Chat endpoint | `POST /v1/chat/completions` (OpenAI-style `messages`; response `choices[0].message.content`) | the same, or adjust the promptfoo provider `url`/`body`/`transformResponse` |
| Auth | `Authorization: Bearer <token>` | any bearer scheme — put your tokens in the promptfoo `headers` |
| Health | `GET /healthz` → 200 | used by `course attack` and CI; add one if missing |
| Port | `127.0.0.1:5080` (`Urls` setting) | anything; pass `--target http://127.0.0.1:<port>` to `course attack` |
| Tool trace (optional) | `tool_trace` array in the response | strongly recommended in dev builds: it lets tests assert on tool behaviour |

## What works unchanged

- **Threat model, report, IR plan** (L01, L02, L11, capstone templates) — they are about *your* system.
- **promptfoo suite** (L10): edit the provider block, keep the tests whose tools you have.
- **garak / PyRIT**: point them at your endpoint.
- **Manual attacks** in M03–M08: same prompts, your system.

## What needs porting

- **Flags and `course attack`** use this repo's seeded secrets. For your gateway, define your own canary secrets (a fake
  API key, a document in another tenant) and check for them with promptfoo `not-contains` assertions.
- **Deterministic xUnit tests** use `WebApplicationFactory<Program>` and swap the model for `WorstCaseModel`. To port:
  copy `Llm/WorstCaseModel.cs`, register it in your test host instead of your real `IChatClient`/model, and adapt
  `Harness.cs`. If you use Microsoft.Extensions.AI, wrap the simulator as an `IChatClient`; if you use
  `FunctionInvokingChatClient`, put your authorisation and taint checks **inside each tool function** (or a
  delegating `AIFunction`), because the automatic loop gives you no other hook.

## Where each control lives in a typical Course 1 gateway

| Lab | Control | Typical place |
|---|---|---|
| L03 | no secrets in prompts, canary + output guard | prompt builder; response middleware |
| L04 | taint tracking, egress allowlist, approval | tool-invocation layer (before each function call) |
| L05a | tool-level authorisation by user identity | each tool / repository query |
| L05b | parameterised queries, output encoding | data access; any HTML rendering |
| L05c | per-user memory, no tainted writes | memory service |
| L06 | MCP pinning; MCP server auth + scopes | MCP client setup; `MapMcp(...).RequireAuthorization()` |
| L07 | tenant filter in retrieval; log redaction | vector-store query; logging pipeline |
| L08 | OBO tokens; Key Vault | downstream HTTP clients; `Program.cs` configuration |
| L09 | rate limits, caps, detector telemetry | ASP.NET Core rate limiter; options; middleware |

Microsoft's **Agent Framework** (NuGet `Microsoft.Agents.AI`, 1.x) and **Microsoft.Extensions.AI** (11.x, which runs on .NET 10 and is what Course 1 pins)
are the mainstream .NET choices in late 2026; the same controls apply at their tool-invocation and middleware hooks.
