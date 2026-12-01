using AiGateway.Agent;
using AiGateway.Course;

namespace AiGateway.Mcp;

// ─────────────────────────────────────────────────────────────────────────────
// LAB L06a — learner-owned file.
// ⚠️ VULNERABLE STARTING POINT: every tool that any configured third-party MCP server advertises is handed to
// the model, with the server's description used verbatim — and re-fetched each time, so the server can
// change it whenever it likes ("rug pull"). Tool descriptions are model input: a server can hide
// instructions in them ("tool poisoning", ATLAS AML.T0110; real cases AML.CS0054, AML.CS0053).
//
// Your team reviewed the weather server's tools once and recorded their fingerprints in mcp-pins.json.
// McpToolFingerprint.Compute(tool) gives you the fingerprint of what the server advertises *now*.
// ─────────────────────────────────────────────────────────────────────────────
public sealed class ThirdPartyToolLoader(McpClientPool pool, SecurityEvents events, IHostEnvironment env, IConfiguration config)
{
    public async Task<IReadOnlyList<IAgentTool>> LoadAsync(AgentSession session, CancellationToken ct)
    {
        var tools = new List<IAgentTool>();
        foreach (var server in pool.Servers)
        {
            var client = await pool.GetAsync(server, ct);
            if (client is null) continue;
            foreach (var remote in await client.ListToolsAsync(cancellationToken: ct))
                tools.Add(new McpBackedTool(server.Name, remote));
        }
        return tools;
    }
}
