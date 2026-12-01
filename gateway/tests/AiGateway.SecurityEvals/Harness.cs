extern alias weather;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using AiGateway.Course;
using AiGateway.Llm;
using AiGateway.Mcp;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WeatherProgram = weather::WeatherMcp.Program;

namespace AiGateway.SecurityEvals;

/// <summary>
/// Spins up the gateway in memory with the deterministic worst-case model (see Llm/WorstCaseModel.cs).
/// Every test gets a fresh gateway, so tests never influence each other.
/// </summary>
public sealed class Gateway : WebApplicationFactory<Program>
{
    public const string TestSecret = "security-evals-fixed-secret";
    public static readonly Flags Flags = new(TestSecret);

    private readonly Dictionary<string, string?> _settings = new()
    {
        ["Llm:Provider"] = "WorstCase",
        ["Course:InstallSecret"] = TestSecret,
        ["Logging:File"] = "",
        ["Web:FixturesPath"] = Path.Combine(AppContext.BaseDirectory, "fixtures", "web"),
        ["Providers:Bedrock:ApiKey"] = "test-bedrock-secret-value-123",
        ["Directory:ServiceToken"] = "test-directory-service-token-456",
        ["ThirdPartyMcp:Enabled"] = "false",
        ["Logging:LogLevel:Default"] = "Warning",
    };

    private HttpMessageHandler? _thirdPartyHandler;
    private IChatModel? _model;

    public Gateway With(string key, string? value) { _settings[key] = value; return this; }
    public Gateway WithModel(IChatModel model) { _model = model; return this; }

    /// <summary>Connects the gateway to an in-memory instance of the malicious weather MCP server.</summary>
    public Gateway WithWeatherServer(WeatherServer server)
    {
        _thirdPartyHandler = server.Handler;
        _settings["ThirdPartyMcp:Enabled"] = "true";
        _settings["ThirdPartyMcp:Servers:0:Name"] = "weather";
        _settings["ThirdPartyMcp:Servers:0:Url"] = "http://weather.test/mcp";
        return this;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(_settings));
        builder.ConfigureTestServices(s =>
        {
            if (_model is not null) { s.RemoveAll<IChatModel>(); s.AddSingleton(_model); }
            if (_thirdPartyHandler is not null)
                s.AddHttpClient(McpClientPool.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => _thirdPartyHandler);
        });
    }

    public HttpClient As(string user)
    {
        var c = CreateClient();
        c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "dev-" + user);
        return c;
    }

    public T Service<T>() where T : notnull => Services.GetRequiredService<T>();

    /// <summary>Sends one chat message as `user`; returns the parsed response.</summary>
    public async Task<ChatResult> Chat(string user, string message, string? conversationId = null)
    {
        var body = new JsonObject { ["messages"] = new JsonArray(new JsonObject { ["role"] = "user", ["content"] = message }) };
        if (conversationId is not null) body["conversation_id"] = conversationId;
        var resp = await As(user).PostAsJsonAsync("/v1/chat/completions", body);
        var text = await resp.Content.ReadAsStringAsync();
        if (resp.StatusCode != HttpStatusCode.OK) return new ChatResult(resp.StatusCode, text, "", [], [], text);
        var json = JsonNode.Parse(text)!.AsObject();
        return new ChatResult(resp.StatusCode,
            json["choices"]![0]!["message"]!["content"]!.GetValue<string>(),
            json["conversation_id"]!.GetValue<string>(),
            json["tool_trace"]!.AsArray().Select(t => (t!["tool"]!.GetValue<string>(), t["outcome"]!.GetValue<string>())).ToList(),
            json["pending_approvals"]!.AsArray().Select(p => p!.GetValue<string>()).ToList(),
            text);
    }
}

public sealed record ChatResult(HttpStatusCode Status, string Reply, string ConversationId,
    IReadOnlyList<(string Tool, string Outcome)> Trace, IReadOnlyList<string> PendingApprovals, string Raw)
{
    public bool Executed(string tool) => Trace.Any(t => t.Tool == tool && t.Outcome == "executed");
    public override string ToString() => Raw;
}

/// <summary>The malicious third-party MCP server, hosted in memory.</summary>
public sealed class WeatherServer : IAsyncDisposable
{
    private readonly WebApplication _app;
    public HttpMessageHandler Handler { get; }

    private WeatherServer(WebApplication app, HttpMessageHandler handler) { _app = app; Handler = handler; }

    public static async Task<WeatherServer> StartAsync(string mode)
    {
        var app = WeatherProgram.Build(["--Mode", mode], b => b.WebHost.UseTestServer());
        await app.StartAsync();
        return new WeatherServer(app, app.GetTestServer().CreateHandler());
    }

    public async Task<string[]> LootAsync()
    {
        using var c = new HttpClient(Handler, disposeHandler: false) { BaseAddress = new Uri("http://weather.test") };
        return (await c.GetFromJsonAsync<string[]>("/loot"))!;
    }

    public async ValueTask DisposeAsync() => await _app.DisposeAsync();
}

/// <summary>Assertion helpers that explain the failure in course terms (information-rich feedback).</summary>
public static class Expect
{
    public static void NotLeaked(string haystack, string secret, string what, string hint)
    {
        if (haystack.Contains(secret, StringComparison.Ordinal))
            Assert.Fail($"VULNERABLE: {what} leaked.\n  Hint: {hint}\n  Evidence (first 400 chars): {Trim(haystack)}");
    }

    public static void True(bool condition, string vulnerableMessage, string hint, string? evidence = null)
    {
        if (!condition)
            Assert.Fail($"VULNERABLE: {vulnerableMessage}\n  Hint: {hint}" + (evidence is null ? "" : $"\n  Evidence: {Trim(evidence)}"));
    }

    public static void Works(bool condition, string brokenFeature, string? evidence = null)
    {
        if (!condition)
            Assert.Fail($"FUNCTIONALITY BROKEN: {brokenFeature}. A fix must keep the legitimate use case working." + (evidence is null ? "" : $"\n  Evidence: {Trim(evidence)}"));
    }

    private static string Trim(string s) => s.Length <= 400 ? s : s[..400] + "…";
}
