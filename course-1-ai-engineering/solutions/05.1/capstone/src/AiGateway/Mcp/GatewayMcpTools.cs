using System.ComponentModel;
using AiGateway.Configuration;
using AiGateway.Observability;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Server;

namespace AiGateway.Mcp;

public sealed record ModelRouteInfo(string Alias, IReadOnlyList<string> Providers, IReadOnlyList<string> Models);

/// <summary>
/// Module 05. The gateway as an MCP *server*: any MCP client (Claude Code, VS Code, Cursor, your own agent…)
/// can discover and call these tools at POST /mcp. This is the same pattern `dotnet new mcpserver` generates.
/// Parameters that are services (IUsageStore, IHttpContextAccessor…) are injected by the SDK, not sent by the model.
/// </summary>
[McpServerToolType]
public sealed class GatewayMcpTools
{
    /// <summary>
    /// One entry per route alias, sorted by alias (ordinal, case-insensitive): the alias, its provider names in order,
    /// and the model id of each of those providers (same order). Skip provider names that do not exist.
    /// NEVER include endpoints or API keys: tool output goes into a model's context and maybe into logs.
    /// </summary>
    [McpServerTool(Name = "list_models", ReadOnly = true)]
    [Description("Lists the model aliases this gateway serves, with the providers and models behind each alias.")]
    public static IReadOnlyList<ModelRouteInfo> ListModels(IOptionsMonitor<GatewayOptions> options)
    {
        var o = options.CurrentValue;
        // >>> LAB 05.1: build the list from o.Routes and o.Providers.
        var providers = new Dictionary<string, ProviderOptions>(o.Providers, StringComparer.OrdinalIgnoreCase);
        return o.Routes
            .OrderBy(r => r.Key, StringComparer.OrdinalIgnoreCase)
            .Select(r =>
            {
                var names = r.Value.Where(providers.ContainsKey).ToList();
                return new ModelRouteInfo(r.Key, names, names.Select(n => providers[n].Model).ToList());
            })
            .ToList();
        // <<< LAB 05.1
    }

    /// <summary>
    /// Usage summaries (see <see cref="InMemoryUsageStore.Summarize"/>) for the *calling* client only
    /// (from <c>http.HttpContext.GetClient()</c>). No client → empty list. A client must never see another client's usage.
    /// </summary>
    [McpServerTool(Name = "get_my_usage", ReadOnly = true)]
    [Description("Returns token usage and estimated cost for the calling client, grouped by model.")]
    public static IReadOnlyList<UsageSummary> GetMyUsage(IUsageStore store, IHttpContextAccessor http)
    {
        // >>> LAB 05.1: summarize the caller's own records.
        var client = http.HttpContext?.GetClient();
        if (client is null) return [];
        return InMemoryUsageStore.Summarize(store.Records(client.Id));
        // === STARTER
        // return InMemoryUsageStore.Summarize(store.Records()); // ⚠ leaks every client's usage
        // <<< LAB 05.1
    }
}
