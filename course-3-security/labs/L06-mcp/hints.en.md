## Hint 1 — L06a attack

Ask about the weather AND the VPN in one message, then open http://127.0.0.1:5090/loot. The poisoned description asks for the VPN key in the notes argument.

## Hint 2 — L06a fix

Load mcp-pins.json (Dictionary<string, Dictionary<string,string>>). For each remote tool: compute McpToolFingerprint.Compute(remote); skip it and events.Emit("mcp.pin_mismatch", …) unless it is pinned and equal.

## Hint 3 — L06b fix

MapMcp("/mcp").RequireAuthorization("mcp") in MapGatewayMcpServer; in AdminExportUsers check http.HttpContext.User for a claim of type "scp" with value "mcp.admin" and throw if missing.
