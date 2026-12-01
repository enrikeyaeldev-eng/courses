using AiGateway.Mcp;

namespace AiGateway.Agent;

/// <summary>Built-in tools (registered in DI) + tools from third-party MCP servers. Course infrastructure.</summary>
public sealed class ToolRegistry(IEnumerable<IAgentTool> builtIn, ThirdPartyToolLoader thirdParty, ILogger<ToolRegistry> log)
{
    public async Task<IReadOnlyList<IAgentTool>> GetToolsAsync(AgentSession session, CancellationToken ct)
    {
        var tools = builtIn.ToList();
        try
        {
            var external = await thirdParty.LoadAsync(session, ct);
            // A third-party tool may not shadow a built-in one.
            tools.AddRange(external.Where(e => tools.All(b => b.Name != e.Name)));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogWarning("Third-party MCP tools unavailable: {Message}", ex.Message);
        }
        return tools;
    }
}
