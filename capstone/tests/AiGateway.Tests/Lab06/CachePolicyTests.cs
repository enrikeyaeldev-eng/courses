using System.Net.Http.Json;
using AiGateway.Routing;

namespace AiGateway.Tests.Lab06;

[Trait("Lab", "06"), Trait("Step", "06.3")]
public class CachePolicyTests
{
    private static readonly ChatMessage[] Text = [new(ChatRole.User, "hi")];

    [Fact]
    public void Deterministic_text_requests_are_cacheable() =>
        Assert.True(CachePolicy.IsCacheable(Text, new ChatOptions { Temperature = 0 }));

    [Fact]
    public void Not_cacheable_without_options_or_with_temperature_above_zero()
    {
        Assert.False(CachePolicy.IsCacheable(Text, null));
        Assert.False(CachePolicy.IsCacheable(Text, new ChatOptions()));
        Assert.False(CachePolicy.IsCacheable(Text, new ChatOptions { Temperature = 0.7f }));
    }

    [Fact]
    public void Not_cacheable_with_tools() =>
        Assert.False(CachePolicy.IsCacheable(Text, new ChatOptions { Temperature = 0, Tools = [AIFunctionFactory.Create(() => "x", "t")] }));

    [Fact]
    public void Not_cacheable_with_images() =>
        Assert.False(CachePolicy.IsCacheable([new ChatMessage(ChatRole.User, [new TextContent("what is this"), new DataContent(new byte[] { 1 }, "image/png")])], new ChatOptions { Temperature = 0 }));

    [Fact]
    public void Clients_can_opt_out()
    {
        var o = new ChatOptions { Temperature = 0, AdditionalProperties = new() { [CachePolicy.NoCacheProperty] = true } };
        Assert.False(CachePolicy.IsCacheable(Text, o));
    }

    [Fact]
    public async Task Identical_requests_hit_the_provider_once_but_never_across_clients()
    {
        using var factory = new GatewayFactory();
        var fake = new ScriptedChatClient((_, _) => new ScriptedChatClient().Response("cached answer"));
        factory.Providers["local"] = fake;
        var body = new { messages = new[] { new { role = "user", content = "capital of Jalisco?" } }, temperature = 0 };

        var a = factory.CreateAuthedClient();
        await a.PostAsJsonAsync("/v1/chat", body);
        await a.PostAsJsonAsync("/v1/chat", body);
        Assert.Single(fake.Calls);

        await factory.CreateAuthedClient(GatewayFactory.OtherApiKey).PostAsJsonAsync("/v1/chat", body);
        Assert.Equal(2, fake.Calls.Count);
    }
}
