using System.Diagnostics.Metrics;
using System.Net.Http.Json;
using AiGateway.Llm;
using AiGateway.Observability;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Tests.Lab07;

[Trait("Lab", "07"), Trait("Step", "07.1")]
public class UsageTrackingTests
{
    private static readonly CostCalculator Costs = new(new Dictionary<string, ModelPrice> { ["fake-model"] = new() { InputPerMillion = 1_000_000m, OutputPerMillion = 2_000_000m } });
    private static ChatOptions For(string client) => new ChatOptions().WithClient(client);

    [Fact]
    public async Task Records_tokens_and_cost_per_client()
    {
        var store = new InMemoryUsageStore();
        var client = new UsageTrackingChatClient(new ScriptedChatClient().Then("hi", input: 7, output: 3), store, Costs);

        await client.GetResponseAsync([new ChatMessage(ChatRole.User, "x")], For("team-a"));

        var r = Assert.Single(store.Records());
        Assert.Equal(("team-a", "fake-model", 7L, 3L, 13m), (r.ClientId, r.Model, r.InputTokens, r.OutputTokens, r.CostUsd));
    }

    [Fact]
    public async Task Streaming_is_recorded_when_the_stream_ends()
    {
        var store = new InMemoryUsageStore();
        var client = new UsageTrackingChatClient(new ScriptedChatClient().Then("hello world", input: 4, output: 2), store, Costs);

        var text = "";
        await foreach (var u in client.GetStreamingResponseAsync([new ChatMessage(ChatRole.User, "x")], For("team-b"))) text += u.Text;

        Assert.Equal("hello world", text);
        var r = Assert.Single(store.Records());
        Assert.Equal(("team-b", 4L, 2L), (r.ClientId, r.InputTokens, r.OutputTokens));
    }

    [Fact]
    public async Task Emits_token_metrics()
    {
        var seen = new List<(string Instrument, long Value)>();
        using var listener = new MeterListener();
        listener.InstrumentPublished = (i, l) => { if (i.Meter.Name == GatewayTelemetry.SourceName) l.EnableMeasurementEvents(i); };
        listener.SetMeasurementEventCallback<long>((i, v, tags, _) =>
        {
            if (tags.ToArray().Any(t => t.Key == "client" && (string?)t.Value == "metrics-client")) seen.Add((i.Name, v));
        });
        listener.Start();

        var client = new UsageTrackingChatClient(new ScriptedChatClient().Then("hi", input: 7, output: 3), new InMemoryUsageStore(), Costs);
        await client.GetResponseAsync([new ChatMessage(ChatRole.User, "x")], For("metrics-client"));

        Assert.Contains(("gateway.tokens", 7L), seen);
        Assert.Contains(("gateway.tokens", 3L), seen);
    }

    [Fact]
    public async Task Cache_hits_are_not_billed_and_usage_endpoint_shows_only_my_usage()
    {
        using var factory = new GatewayFactory();
        factory.Providers["local"] = new ScriptedChatClient((_, _) => new ScriptedChatClient().Response("ok", 10, 5));
        var http = factory.CreateAuthedClient();
        var body = new { messages = new[] { new { role = "user", content = "same" } }, temperature = 0 };
        await http.PostAsJsonAsync("/v1/chat", body);
        await http.PostAsJsonAsync("/v1/chat", body); // cache hit
        factory.Services.GetRequiredService<IUsageStore>().Record(new UsageRecord(DateTimeOffset.UtcNow, "other", "x", 1, 1, 0));

        var summaries = await http.GetFromJsonAsync<List<UsageSummary>>("/v1/usage");
        var s = Assert.Single(summaries!);
        Assert.Equal(("test", 1, 10L), (s.ClientId, s.Requests, s.InputTokens));
    }
}
