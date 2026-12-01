**English** · [Español](quiz.es.md)

# Retrieval check

Answer each question **from memory, out loud or on paper**, before opening the answer. Getting it wrong first and then checking is what makes it stick.

**1. What does MCP standardize?**

<details><summary>Answer</summary>

How AI clients discover and call tools (and read resources/prompts) from servers, over JSON-RPC on stdio or Streamable HTTP.
</details>

**2. What changed in the MCP spec revision 2026-07-28?**

- A) It added WebSockets
- B) It became stateless: no required handshake or session id
- C) It removed tools

<details><summary>Answer</summary>

B) It became stateless: no required handshake or session id — Roots, Sampling, Logging and HTTP+SSE were deprecated too.
</details>

**3. Command to scaffold an HTTP MCP server with the .NET 10 SDK?**

<details><summary>Answer</summary>

dotnet new mcpserver -n Name --transport remote
</details>

**4. Why does McpToolSource mark third-party tools as ReadsUntrustedContent?**

- A) They are slow
- B) You don't control what another server returns, so it's untrusted input to your model
- C) MCP requires it

<details><summary>Answer</summary>

B) You don't control what another server returns, so it's untrusted input to your model — Feeds the trifecta check.
</details>

**5. get_my_usage returns every client's usage. What kind of bug is that?**

- A) Performance
- B) Data leak between tenants (missing scoping)
- C) Cosmetic

<details><summary>Answer</summary>

B) Data leak between tenants (missing scoping) — Always scope to the caller.
</details>

[Back to the module](README.md)
