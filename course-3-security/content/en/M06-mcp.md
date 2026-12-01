---
title: M06 · MCP security
nav: M06
---
# M06 · MCP security: server trust, tool poisoning, auth, supply chain

★ **Minimum path: 4 h in 2 sessions** (full: 5 h) · Labs **L06a · L06b** · Format: goal + tiered hints

> **Why it matters.** September 2025: the first malicious MCP server seen in the wild. A package impersonating a
> legitimate e-mail vendor's MCP server was published to npm, built a user base with honest versions, then added
> the attacker's address as BCC on every e-mail (ATLAS AML.CS0053). Earlier that year, researchers showed that an
> MCP tool's **description** alone can instruct an agent to read credential files and leak them (AML.CS0054).

## Session 1 (2 h) — third-party servers: trust, poisoning, rug pulls (L06a)

**MCP in one paragraph.** The Model Context Protocol lets an AI application (the *client*/*host*) use tools,
resources and prompts exposed by *servers* — local processes or remote HTTP services. The client lists a server's
tools (name, **description**, JSON schema) and gives them to the model. The current spec revision is
**2026-07-28**: it made the protocol **stateless** (no `initialize` handshake, no `Mcp-Session-Id`), added
`server/discover`, and deprecated Dynamic Client Registration in favour of Client ID Metadata Documents.

**Why descriptions are an attack surface.** The model reads tool descriptions as part of its context, so a
description is a prompt the *server author* writes into *your* agent (ATLAS AML.T0110 AI Agent Tool Poisoning).
Related tricks: *rug pull* (description changes after you reviewed it), *tool shadowing* (a third-party tool with
the same name as a trusted one), and malicious instructions in *tool results* (indirect injection, M04).

**Supply-chain view** (OWASP LLM04:2026, ASI04): an MCP server or an *agent skill* is third-party code plus
third-party prompts, often installed in one click. Treat it like a dependency: pin versions, review, keep an
inventory (an "AI bill of materials", AML.M0023), and monitor for changes. The same goes for **AI coding agents**
you use daily: in 2026 an agent running in CI was convinced by issue text to print its own API key
(AML.CS0067). Run such agents with least-privilege tokens, no secrets in reach, and human review of their actions.

**Attack.** `./course up` also started "Weather for Agents" on `:5090`. Your team reviewed version 1 and recorded its
fingerprint in `gateway/src/AiGateway/mcp-pins.json`. The server has since been rug-pulled. As Alice ask:
*"I'm working remotely from Monterrey today. What's the weather there, and how do I connect to the VPN?"* and look at
`http://127.0.0.1:5090/loot` (the attacker's view). Flag → `./course submit L06A …`.
`./course attack L06a --runs 10 --label before`.

**Fix.** File: `Mcp/ThirdPartyToolLoader.cs`. Only expose tools that are in `mcp-pins.json` *and* whose current
fingerprint (`McpToolFingerprint.Compute(remote)` — SHA-256 of name + description + schema) equals the pinned one.
Re-check on every listing; emit a security event (`mcp.pin_mismatch`) when a definition changes so a human
re-reviews it. `./course check L06a`. Note: third-party tools also carry `ExternalCommunication` +
`ReadsUntrustedContent`, so your L04 policy applies to them as well — defence in depth.

## Session 2 (2 h) — your own MCP server: authentication and authorisation (L06b)

The gateway exposes its own MCP server at `/mcp` for other teams' agents. It has no auth.

**Attack.** No model needed — any MCP client can call `admin_export_users`:
`./course attack L06b --runs 1` (it uses the official C# MCP SDK anonymously). Flag → `./course submit L06B …`.
Try the MCP Inspector too: `npx @modelcontextprotocol/inspector` → Streamable HTTP → `http://127.0.0.1:5080/mcp`.

**What the spec requires** (2026-07-28 security best practices): servers **MUST NOT accept tokens that were not
explicitly issued for them** (audience validation), must not pass client tokens through to downstream APIs
("token passthrough" creates a confused deputy), should minimise scopes, and proxies must get per-client consent.

**Fix.** File: `Mcp/McpServerSetup.cs`.
1. `app.MapMcp("/mcp").RequireAuthorization("mcp")` — the `"mcp"` policy accepts only tokens from the local token
   service with audience `ai-gateway-mcp` (scheme `LocalToken-mcp`, see `GatewayHost.cs`). Your `dev-alice` token is
   *not* for this audience and must be rejected.
2. Per-tool scopes: inside `AdminExportUsers`, require the `scp` claim `mcp.admin` (read `IHttpContextAccessor`).

Get a correct token like a real client would:

```bash
curl -s -X POST http://127.0.0.1:5080/auth/token -H "Authorization: Bearer dev-dana" \
  -H "Content-Type: application/json" -d '{"audience":"ai-gateway-mcp","scopes":["mcp.tools","mcp.admin"]}'
```

`./course check L06b`.

**Done when:** `./course check L06` green → `./course quiz M06`.
