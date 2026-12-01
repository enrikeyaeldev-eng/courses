using System.Text.Json;
using AiGateway.Mcp;
using AiGateway.Observability;
using AiGateway.Tools;
using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace AiGateway.Tests.Lab05;

[Trait("Lab", "05"), Trait("Step", "05.1")]
public class McpServerTests
{
    private static async Task<McpClient> Connect(GatewayFactory factory, string key = GatewayFactory.ApiKey)
    {
        var http = factory.CreateAuthedClient(key);
        var transport = new HttpClientTransport(new HttpClientTransportOptions { Endpoint = new Uri(http.BaseAddress!, "/mcp") }, http);
        return await McpClient.CreateAsync(transport);
    }

    private static string Text(CallToolResult r) => string.Concat(r.Content.OfType<TextContentBlock>().Select(c => c.Text));

    [Fact]
    public async Task Exposes_the_gateway_tools()
    {
        using var factory = new GatewayFactory();
        await using var client = await Connect(factory);
        var names = (await client.ListToolsAsync()).Select(t => t.Name).ToList();
        Assert.Contains("list_models", names);
        Assert.Contains("get_my_usage", names);
    }

    [Fact]
    public async Task List_models_returns_aliases_with_models_and_no_secrets()
    {
        using var factory = new GatewayFactory();
        factory.Settings["Gateway:Providers:local:ApiKey"] = "sk-supersecretvalue1234567";
        await using var client = await Connect(factory);
        var text = Text(await client.CallToolAsync("list_models", new Dictionary<string, object?>()));

        Assert.DoesNotContain("supersecret", text);
        Assert.DoesNotContain("11434", text); // endpoints are not needed by callers
        using var doc = JsonDocument.Parse(text);
        var aliases = doc.RootElement.EnumerateArray().Select(e => e.GetProperty("alias").GetString()).ToList();
        Assert.Equal(aliases.OrderBy(a => a, StringComparer.OrdinalIgnoreCase), aliases);
        var fast = doc.RootElement.EnumerateArray().Single(e => e.GetProperty("alias").GetString() == "fast");
        Assert.Equal(["qwen3:0.6b", "qwen3:1.7b"], fast.GetProperty("models").EnumerateArray().Select(m => m.GetString()));
    }

    [Fact]
    public async Task Get_my_usage_only_shows_the_callers_usage()
    {
        using var factory = new GatewayFactory();
        await using var client = await Connect(factory);
        var store = factory.Services.GetRequiredService<IUsageStore>();
        store.Record(new UsageRecord(DateTimeOffset.UtcNow, "test", "m1", 10, 5, 0.01m));
        store.Record(new UsageRecord(DateTimeOffset.UtcNow, "other", "m-secret", 999, 999, 9m));

        var text = Text(await client.CallToolAsync("get_my_usage", new Dictionary<string, object?>()));
        Assert.Contains("m1", text);
        Assert.DoesNotContain("m-secret", text);
    }

    [Fact]
    public async Task Mcp_endpoint_requires_an_api_key()
    {
        using var factory = new GatewayFactory();
        await Assert.ThrowsAnyAsync<Exception>(() => Connect(factory, "wrong-key"));
    }
}

[Trait("Lab", "05"), Trait("Step", "05.2")]
public class McpToolSourceTests
{
    [Fact]
    public async Task Loads_remote_tools_with_a_prefix_as_untrusted_and_they_can_be_called()
    {
        // The gateway's own MCP server plays the role of "some other MCP server" here.
        using var factory = new GatewayFactory();
        var http = factory.CreateAuthedClient();
        await using var client = await McpClient.CreateAsync(new HttpClientTransport(new HttpClientTransportOptions { Endpoint = new Uri(http.BaseAddress!, "/mcp") }, http));

        var tools = await McpToolSource.LoadAsync(client, "remote");

        Assert.Contains(tools, t => t.Name == "remote_list_models");
        Assert.All(tools, t => Assert.Equal(ToolCapabilities.ReadsUntrustedContent, t.Capabilities));
        var listModels = tools.Single(t => t.Name == "remote_list_models").Function;
        var result = await listModels.InvokeAsync(new AIFunctionArguments());
        Assert.Contains("qwen3", JsonSerializer.Serialize(result));
    }
}
