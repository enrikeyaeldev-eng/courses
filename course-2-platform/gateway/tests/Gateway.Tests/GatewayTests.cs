using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Gateway.Tests;

public sealed class GatewayTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private HttpClient Client(params (string Key, string Value)[] settings) =>
        factory.WithWebHostBuilder(b =>
        {
            b.UseSetting("Mock:LatencyMs", "0");
            b.UseSetting("Mock:StreamDelayMs", "0");
            foreach (var (k, v) in settings) b.UseSetting(k, v);
        }).CreateClient();

    private static object Chat(string text, bool stream = false) =>
        new { messages = new[] { new { role = "user", content = text } }, stream };

    [Fact]
    public async Task Healthz_is_ok()
    {
        var resp = await Client().GetAsync("/healthz", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
    }

    [Fact]
    public async Task Readyz_is_ok_with_mock_and_no_vector_store()
    {
        var resp = await Client().GetAsync("/readyz", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
    }

    [Fact]
    public async Task Readyz_fails_when_chaos_says_so()
    {
        var resp = await Client(("Chaos:FailReadiness", "true")).GetAsync("/readyz", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, resp.StatusCode);
    }

    [Fact]
    public async Task Chat_returns_deterministic_mock_answer_with_usage()
    {
        var ct = TestContext.Current.CancellationToken;
        var resp = await Client().PostAsJsonAsync("/v1/chat/completions", Chat("hello gateway"), ct);
        resp.EnsureSuccessStatusCode();
        var json = await resp.Content.ReadFromJsonAsync<JsonObject>(ct);
        Assert.Equal("[mock] You said: hello gateway", json!["choices"]![0]!["message"]!["content"]!.GetValue<string>());
        Assert.True(json["usage"]!["total_tokens"]!.GetValue<int>() > 0);
    }

    [Fact]
    public async Task Chat_streams_server_sent_events_and_ends_with_done()
    {
        var ct = TestContext.Current.CancellationToken;
        var resp = await Client().PostAsJsonAsync("/v1/chat/completions", Chat("stream please", stream: true), ct);
        resp.EnsureSuccessStatusCode();
        Assert.Equal("text/event-stream", resp.Content.Headers.ContentType?.MediaType);
        var body = await resp.Content.ReadAsStringAsync(ct);
        Assert.Contains("\"object\":\"chat.completion.chunk\"", body);
        Assert.EndsWith("data: [DONE]\n\n", body);
    }

    [Fact]
    public async Task Api_key_is_enforced_when_configured()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = Client(("Gateway:ApiKey", "s3cret"));
        var denied = await client.PostAsJsonAsync("/v1/chat/completions", Chat("hi"), ct);
        Assert.Equal(HttpStatusCode.Unauthorized, denied.StatusCode);

        client.DefaultRequestHeaders.Authorization = new("Bearer", "s3cret");
        var allowed = await client.PostAsJsonAsync("/v1/chat/completions", Chat("hi"), ct);
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
    }

    [Fact]
    public async Task Rag_returns_503_without_vector_store()
    {
        var ct = TestContext.Current.CancellationToken;
        var resp = await Client().PostAsJsonAsync("/v1/rag/query", new { query = "x" }, ct);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, resp.StatusCode);
    }

    [Fact]
    public void Cost_is_computed_from_price_table()
    {
        var telemetry = factory.Services.GetService(typeof(GatewayTelemetry)) as GatewayTelemetry;
        // mock-small: $1 per 1M input, $3 per 1M output
        Assert.Equal(4.0, telemetry!.EstimateCost("mock-small", new Usage(1_000_000, 1_000_000)), 6);
    }

    [Fact]
    public void Embeddings_are_deterministic_and_normalised()
    {
        var a = HashingEmbedder.Embed("kubernetes pods and services", 64);
        var b = HashingEmbedder.Embed("kubernetes pods and services", 64);
        Assert.Equal(a, b);
        Assert.Equal(1.0, Math.Sqrt(a.Sum(x => (double)x * x)), 3);
    }
}
