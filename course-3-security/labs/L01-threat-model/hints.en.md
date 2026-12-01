## Hint 1 — Start from the data flow, not from threats

List every arrow in GatewayHost.cs and AgentRunner.cs: client→API, API→model, model→tools, tools→directory API, web→context, RAG→context, MCP server↔agent. Each arrow that crosses from less to more trusted is a trust boundary.

## Hint 2 — One threat per letter per boundary

Walk STRIDE on each boundary. If you are stuck on R (repudiation): can you prove which user caused which tool call? On D: what stops one user from spending all the tokens?

## Hint 3 — Mapping

Use LLM01:2026 for injections, LLM02:2026 for leaks, LLM03:2026 for excessive agency, ASI03 for identity/privilege, ASI04 for MCP supply chain, ASI06 for memory. Compare with labs/L01-threat-model/solution/threat-model.yaml only after your check is green.
