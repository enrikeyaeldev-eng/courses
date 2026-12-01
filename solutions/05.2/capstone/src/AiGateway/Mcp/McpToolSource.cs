using AiGateway.Tools;
using ModelContextProtocol.Client;

namespace AiGateway.Mcp;

/// <summary>Module 05. The gateway as an MCP *client*: borrow tools from another MCP server.</summary>
public static class McpToolSource
{
    /// <summary>
    /// Lists the server's tools and turns each one into a <see cref="GatewayTool"/>:
    ///  - rename to "{prefix}_{original name}" (use <c>McpClientTool.WithName</c>) so names from different servers can't clash,
    ///  - capabilities = <see cref="ToolCapabilities.ReadsUntrustedContent"/>: you do not control what another server returns,
    ///    so its output is untrusted input to your model.
    /// <c>McpClientTool</c> already is an <c>AIFunction</c>, so it can be used directly.
    /// </summary>
    public static async Task<IReadOnlyList<GatewayTool>> LoadAsync(McpClient client, string prefix, CancellationToken cancellationToken = default)
    {
        // >>> LAB 05.2: list, rename, wrap.
        var tools = await client.ListToolsAsync(cancellationToken: cancellationToken);
        return tools
            .Select(t => new GatewayTool(t.WithName($"{prefix}_{t.Name}"), ToolCapabilities.ReadsUntrustedContent))
            .ToList();
        // <<< LAB 05.2
    }
}

/// <summary>At startup, connects to Gateway:McpServerUrl (if set) and registers its tools. Provided.</summary>
public sealed class McpToolLoader(ToolRegistry registry, Microsoft.Extensions.Options.IOptions<Configuration.GatewayOptions> options, ILogger<McpToolLoader> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var url = options.Value.McpServerUrl;
        if (string.IsNullOrWhiteSpace(url)) return;
        try
        {
            var transport = new HttpClientTransport(new HttpClientTransportOptions { Endpoint = new Uri(url) });
            var client = await McpClient.CreateAsync(transport, cancellationToken: stoppingToken);
            foreach (var tool in await McpToolSource.LoadAsync(client, "ext", stoppingToken)) registry.Register(tool);
            logger.LogInformation("Registered tools from MCP server {Url}", url);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Could not load tools from MCP server {Url}", url);
        }
    }
}
