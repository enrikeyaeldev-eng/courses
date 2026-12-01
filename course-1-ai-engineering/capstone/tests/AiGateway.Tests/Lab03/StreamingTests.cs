using System.Net.Http.Json;
using System.Text;
using AiGateway.Chat;
using Microsoft.AspNetCore.Http;

namespace AiGateway.Tests.Lab03;

[Trait("Lab", "03"), Trait("Step", "03.3")]
public class StreamingTests
{
    private static async IAsyncEnumerable<ChatResponseUpdate> Updates(params string[] parts)
    {
        foreach (var p in parts)
        {
            await Task.Yield();
            yield return new ChatResponseUpdate(ChatRole.Assistant, p);
        }
        yield return new ChatResponseUpdate { FinishReason = ChatFinishReason.Stop };
    }

    private static async Task<(string Body, HttpContext Context)> Run(IAsyncEnumerable<ChatResponseUpdate> updates, CancellationToken ct = default)
    {
        var ctx = new DefaultHttpContext();
        var body = new MemoryStream();
        ctx.Response.Body = body;
        await SseWriter.WriteAsync(ctx.Response, updates, ct);
        return (Encoding.UTF8.GetString(body.ToArray()), ctx);
    }

    [Fact]
    public async Task Writes_one_data_event_per_delta_then_a_done_event()
    {
        var (body, ctx) = await Run(Updates("Ho", "la"));
        Assert.Equal("text/event-stream", ctx.Response.ContentType);
        Assert.Equal("no-cache", ctx.Response.Headers.CacheControl.ToString());
        Assert.Equal("data: {\"delta\":\"Ho\"}\n\ndata: {\"delta\":\"la\"}\n\nevent: done\ndata: {\"finishReason\":\"stop\"}\n\n", body);
    }

    [Fact]
    public async Task Skips_updates_without_text()
    {
        var (body, _) = await Run(Updates("a", "", "b"));
        Assert.Equal(2, body.Split("data: {\"delta\"").Length - 1);
    }

    [Fact]
    public async Task Client_disconnect_stops_quietly()
    {
        using var cts = new CancellationTokenSource();
        async IAsyncEnumerable<ChatResponseUpdate> Endless([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
        {
            for (var i = 0; ; i++)
            {
                ct.ThrowIfCancellationRequested();
                if (i == 3) cts.Cancel();
                await Task.Yield();
                yield return new ChatResponseUpdate(ChatRole.Assistant, "x");
            }
        }
        var (body, _) = await Run(Endless(cts.Token), cts.Token); // must not throw
        Assert.DoesNotContain("event: done", body);
    }

    [Fact]
    public async Task Stream_endpoint_streams_the_model_text()
    {
        using var factory = new GatewayFactory();
        factory.Providers["local"] = new ScriptedChatClient("Hola mundo");
        var res = await factory.CreateAuthedClient().PostAsJsonAsync("/v1/chat/stream", new { messages = new[] { new { role = "user", content = "hi" } } });
        var body = await res.Content.ReadAsStringAsync();
        Assert.Equal("text/event-stream", res.Content.Headers.ContentType!.MediaType);
        var text = string.Concat(body.Split('\n').Where(l => l.StartsWith("data: {\"delta\"")).Select(l => System.Text.Json.JsonDocument.Parse(l[6..]).RootElement.GetProperty("delta").GetString()));
        Assert.Equal("Hola mundo", text);
        Assert.Contains("event: done", body);
    }
}
