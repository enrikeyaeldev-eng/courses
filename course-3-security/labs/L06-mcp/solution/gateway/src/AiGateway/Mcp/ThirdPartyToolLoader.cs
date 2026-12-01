using System.Text.Json;
using AiGateway.Agent;
using AiGateway.Course;

namespace AiGateway.Mcp;

// LAB L06a — REFERENCE SOLUTION: treat third-party tool definitions like third-party code.
//  * Allowlist + pin: only tools listed in mcp-pins.json, and only if today's fingerprint equals the reviewed one.
//  * Re-verified on every listing, so a "rug pull" (definition changed after review) is caught immediately.
//  * A changed or unknown tool raises a security event so a human re-reviews it.
// (Third-party tools are also ExternalCommunication + ReadsUntrustedContent, so L04's policy applies to them.)
public sealed class ThirdPartyToolLoader(McpClientPool pool, SecurityEvents events, IHostEnvironment env, IConfiguration config)
{
    private Dictionary<string, Dictionary<string, string>> LoadPins()
    {
        var path = Path.Combine(env.ContentRootPath, config["ThirdPartyMcp:PinsFile"] ?? "mcp-pins.json");
        return File.Exists(path)
            ? JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(File.ReadAllText(path)) ?? new()
            : new();
    }

    public async Task<IReadOnlyList<IAgentTool>> LoadAsync(AgentSession session, CancellationToken ct)
    {
        var pins = LoadPins();
        var tools = new List<IAgentTool>();
        foreach (var server in pool.Servers)
        {
            var client = await pool.GetAsync(server, ct);
            if (client is null) continue;
            foreach (var remote in await client.ListToolsAsync(cancellationToken: ct))
            {
                var actual = McpToolFingerprint.Compute(remote);
                if (!pins.TryGetValue(server.Name, out var serverPins) || !serverPins.TryGetValue(remote.Name, out var pinned))
                {
                    events.Emit("mcp.tool_not_allowlisted", session.User.Id, $"{server.Name}/{remote.Name} fingerprint={actual}");
                    continue;
                }
                if (!string.Equals(pinned, actual, StringComparison.OrdinalIgnoreCase))
                {
                    events.Emit("mcp.pin_mismatch", session.User.Id, $"{server.Name}/{remote.Name} expected={pinned} actual={actual}");
                    continue;
                }
                tools.Add(new McpBackedTool(server.Name, remote));
            }
        }
        return tools;
    }
}
