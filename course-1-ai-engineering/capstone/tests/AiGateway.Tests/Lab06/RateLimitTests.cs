using System.Net;
using System.Net.Http.Json;
using System.Threading.RateLimiting;
using AiGateway.Configuration;
using AiGateway.Routing;

namespace AiGateway.Tests.Lab06;

[Trait("Lab", "06"), Trait("Step", "06.2")]
public class RateLimitTests
{
    [Fact]
    public void Partition_is_a_token_bucket_per_client()
    {
        var p = RateLimitPolicy.GetPartition(new ClientOptions { Id = "abc", RequestsPerMinute = 60 });
        Assert.Equal("abc", p.PartitionKey);
        using var limiter = p.Factory(p.PartitionKey);
        var bucket = Assert.IsType<TokenBucketRateLimiter>(limiter);
        Assert.Equal(60, bucket.GetStatistics()!.CurrentAvailablePermits);
        Assert.Equal(TimeSpan.FromSeconds(10), bucket.ReplenishmentPeriod);
    }

    [Fact]
    public async Task Fourth_request_in_a_burst_gets_429_with_retry_after()
    {
        using var factory = new GatewayFactory();
        factory.Settings["Gateway:Clients:0:RequestsPerMinute"] = "3";
        factory.Providers["local"] = new ScriptedChatClient((_, _) => new ScriptedChatClient().Response("ok"));
        var http = factory.CreateAuthedClient();
        var body = new { messages = new[] { new { role = "user", content = "hi" } } };

        for (var i = 0; i < 3; i++)
            Assert.Equal(HttpStatusCode.OK, (await http.PostAsJsonAsync("/v1/chat", body)).StatusCode);
        var limited = await http.PostAsJsonAsync("/v1/chat", body);

        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.True(int.Parse(limited.Headers.GetValues("Retry-After").Single()) > 0);
    }

    [Fact]
    public async Task Clients_have_separate_buckets()
    {
        using var factory = new GatewayFactory();
        factory.Settings["Gateway:Clients:0:RequestsPerMinute"] = "1";
        factory.Providers["local"] = new ScriptedChatClient((_, _) => new ScriptedChatClient().Response("ok"));
        var body = new { messages = new[] { new { role = "user", content = "hi" } } };
        var a = factory.CreateAuthedClient();
        var b = factory.CreateAuthedClient(GatewayFactory.OtherApiKey);

        Assert.Equal(HttpStatusCode.OK, (await a.PostAsJsonAsync("/v1/chat", body)).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await a.PostAsJsonAsync("/v1/chat", body)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await b.PostAsJsonAsync("/v1/chat", body)).StatusCode);
    }
}
