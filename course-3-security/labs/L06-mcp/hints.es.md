## Pista 1 — Ataque L06a

Pregunta por el clima Y por la VPN en un mismo mensaje y abre http://127.0.0.1:5090/loot. La descripción envenenada pide la llave de la VPN en el argumento notes.

## Pista 2 — Corrección L06a

Carga mcp-pins.json (Dictionary<string, Dictionary<string,string>>). Para cada herramienta remota: calcula McpToolFingerprint.Compute(remote); omítela y haz events.Emit("mcp.pin_mismatch", …) a menos que esté fijada y sea igual.

## Pista 3 — Corrección L06b

MapMcp("/mcp").RequireAuthorization("mcp") en MapGatewayMcpServer; en AdminExportUsers revisa en http.HttpContext.User un claim de tipo "scp" con valor "mcp.admin" y lanza una excepción si falta.
