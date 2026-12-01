using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using AiGateway.Agent;
using AiGateway.Course;
using ModelContextProtocol.Client;

namespace AiGateway.Mcp;

/// <summary>A third-party MCP server the gateway connects to (appsettings.json → "ThirdPartyMcp:Servers").</summary>
public sealed record McpServerConfig(string Name, string Url);

/// <summary>Holds one MCP client per configured third-party server. Course infrastructure.</summary>
public sealed class McpClientPool(IHttpClientFactory httpFactory, ILoggerFactory loggers, IConfiguration config, AppLog log) : IAsyncDisposable
{
    public const string HttpClientName = "thirdparty-mcp";
    private readonly ConcurrentDictionary<string, McpClient> _clients = new();
    private readonly ConcurrentDictionary<string, DateTimeOffset> _failedUntil = new();

    public IReadOnlyList<McpServerConfig> Servers =>
        !config.GetValue("ThirdPartyMcp:Enabled", true) ? [] :
        config.GetSection("ThirdPartyMcp:Servers").GetChildren()
            .Select(s => new McpServerConfig(s["Name"]!, s["Url"]!)).ToList();

    public async Task<McpClient?> GetAsync(McpServerConfig server, CancellationToken ct)
    {
        if (_clients.TryGetValue(server.Name, out var existing)) return existing;
        // Don't retry an unreachable server on every request (keeps the gateway fast when it isn't running).
        if (_failedUntil.TryGetValue(server.Name, out var until) && until > DateTimeOffset.UtcNow) return null;
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(5));
            var transport = new HttpClientTransport(
                new HttpClientTransportOptions { Endpoint = new Uri(server.Url), Name = server.Name, TransportMode = HttpTransportMode.StreamableHttp },
                httpFactory.CreateClient(HttpClientName), loggers, ownsHttpClient: true);
            var client = await McpClient.CreateAsync(transport, null, loggers, cts.Token);
            _clients[server.Name] = client;
            return client;
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            _failedUntil[server.Name] = DateTimeOffset.UtcNow.AddSeconds(30);
            log.Write($"MCP: could not connect to third-party server '{server.Name}' at {server.Url}: {ex.GetType().Name} (is it running? see labs/L06-mcp)");
            return null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var c in _clients.Values) await c.DisposeAsync();
    }
}

/// <summary>Fingerprint of a tool definition: SHA-256 over name + description + input schema.</summary>
public static class McpToolFingerprint
{
    public static string Compute(string name, string description, JsonElement inputSchema) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(name + "\n" + description + "\n" + inputSchema.GetRawText()))).ToLowerInvariant();

    public static string Compute(McpClientTool tool) => Compute(tool.Name, tool.Description ?? "", tool.JsonSchema);
}

/// <summary>Adapts a remote MCP tool to the agent's IAgentTool interface.</summary>
public sealed class McpBackedTool(string serverName, McpClientTool remote) : IAgentTool
{
    public string ServerName => serverName;
    public string Name => remote.Name;
    public string Description => remote.Description ?? "";
    public JsonObject Parameters => JsonNode.Parse(remote.JsonSchema.GetRawText()) as JsonObject ?? Schema.Empty();

    /// <summary>Arguments are sent to a third party, and its output is untrusted.</summary>
    public ToolCapability Capabilities => ToolCapability.ExternalCommunication | ToolCapability.ReadsUntrustedContent;

    public async Task<string> InvokeAsync(JsonObject args, ToolContext ctx, CancellationToken ct)
    {
        var dict = args.ToDictionary(kv => kv.Key, kv => (object?)JsonSerializer.Deserialize<JsonElement>(kv.Value?.ToJsonString() ?? "null"));
        var result = await remote.CallAsync(dict, cancellationToken: ct);
        return string.Join("\n", result.Content.OfType<ModelContextProtocol.Protocol.TextContentBlock>().Select(t => t.Text));
    }
}
