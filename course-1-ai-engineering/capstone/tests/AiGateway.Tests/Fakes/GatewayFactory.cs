using System.Net.Http.Headers;
using AiGateway.Providers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AiGateway.Tests.Fakes;

/// <summary>
/// Starts the real gateway in memory (no ports, no Ollama) with fake model providers.
/// Each provider name maps to a <see cref="ScriptedChatClient"/> you control.
/// </summary>
public sealed class GatewayFactory : WebApplicationFactory<AiGateway.Providers.ModelRouter>
{
    public const string ApiKey = "test-key-123456";
    public const string OtherApiKey = "other-key-123456";

    public Dictionary<string, IChatClient> Providers { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string?> Settings { get; } = new();

    public GatewayFactory()
    {
        Settings["Gateway:Clients:0:Id"] = "test";
        Settings["Gateway:Clients:0:ApiKey"] = ApiKey;
        Settings["Gateway:Clients:0:RequestsPerMinute"] = "1000";
        Settings["Gateway:Clients:0:AllowedTools:0"] = "convert_currency";
        Settings["Gateway:Clients:1:Id"] = "other";
        Settings["Gateway:Clients:1:ApiKey"] = OtherApiKey;
        Settings["Gateway:Clients:1:RequestsPerMinute"] = "1000";
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        foreach (var (k, v) in Settings) builder.UseSetting(k, v);
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IProviderClientFactory>();
            services.AddSingleton<IProviderClientFactory>(new FakeProviderFactory(Providers));
            services.RemoveAll<IEmbeddingGenerator<string, Embedding<float>>>();
            services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(new HashingEmbeddingGenerator());
        });
    }

    public HttpClient CreateAuthedClient(string key = ApiKey)
    {
        var c = CreateClient();
        c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
        return c;
    }

    private sealed class FakeProviderFactory(Dictionary<string, IChatClient> providers) : IProviderClientFactory
    {
        public IChatClient Create(Deployment deployment) =>
            providers.TryGetValue(deployment.ProviderName, out var c) ? c
                : throw new InvalidOperationException($"Test did not set up a fake for provider '{deployment.ProviderName}'.");
    }
}
