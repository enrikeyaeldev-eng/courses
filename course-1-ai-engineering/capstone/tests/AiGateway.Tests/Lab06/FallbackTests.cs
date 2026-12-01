using System.ClientModel.Primitives;
using System.Net;
using AiGateway.Routing;

namespace AiGateway.Tests.Lab06;

[Trait("Lab", "06"), Trait("Step", "06.1")]
public class FallbackTests
{
    private static HttpRequestException Http(HttpStatusCode? code) => new("boom", null, code);

    [Theory]
    [InlineData(null)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.RequestTimeout)]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public void Transient_http_failures(HttpStatusCode? code) =>
        Assert.True(FallbackChatClient.IsTransient(Http(code), CancellationToken.None));

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.NotFound)]
    public void Client_errors_are_not_transient(HttpStatusCode code) =>
        Assert.False(FallbackChatClient.IsTransient(Http(code), CancellationToken.None));

    [Fact]
    public void Timeouts_are_transient_but_caller_cancellation_is_not()
    {
        Assert.True(FallbackChatClient.IsTransient(new TimeoutException(), CancellationToken.None));
        Assert.True(FallbackChatClient.IsTransient(new TaskCanceledException(), CancellationToken.None));
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        Assert.False(FallbackChatClient.IsTransient(new TaskCanceledException(), cts.Token));
        Assert.False(FallbackChatClient.IsTransient(new ArgumentException(), CancellationToken.None));
    }

    [Fact]
    public void OpenAI_sdk_errors_use_their_status() =>
        Assert.True(FallbackChatClient.IsTransient(new System.ClientModel.ClientResultException("x", new FakeResponse(503)), CancellationToken.None));

    [Fact]
    public async Task Falls_back_on_transient_errors()
    {
        var a = new ScriptedChatClient().ThenThrow(Http(HttpStatusCode.ServiceUnavailable));
        var b = new ScriptedChatClient("from b");
        var r = await new FallbackChatClient([("a", a), ("b", b)]).GetResponseAsync([new ChatMessage(ChatRole.User, "hi")]);
        Assert.Equal("from b", r.Text);
        Assert.Single(a.Calls);
        Assert.Single(b.Calls);
    }

    [Fact]
    public async Task Does_not_fall_back_on_client_errors()
    {
        var a = new ScriptedChatClient().ThenThrow(Http(HttpStatusCode.BadRequest));
        var b = new ScriptedChatClient("from b");
        await Assert.ThrowsAsync<HttpRequestException>(() => new FallbackChatClient([("a", a), ("b", b)]).GetResponseAsync([new ChatMessage(ChatRole.User, "hi")]));
        Assert.Empty(b.Calls);
    }

    [Fact]
    public async Task All_failing_throws_with_every_failure()
    {
        var a = new ScriptedChatClient().ThenThrow(Http(null));
        var b = new ScriptedChatClient().ThenThrow(new TimeoutException());
        var ex = await Assert.ThrowsAsync<AllProvidersFailedException>(() => new FallbackChatClient([("a", a), ("b", b)]).GetResponseAsync([new ChatMessage(ChatRole.User, "hi")]));
        Assert.Equal(2, ex.InnerExceptions.Count);
    }

    private sealed class FakeResponse(int status) : PipelineResponse
    {
        public override int Status => status;
        public override string ReasonPhrase => "";
        public override Stream? ContentStream { get; set; }
        public override BinaryData Content => BinaryData.FromString("");
        protected override PipelineResponseHeaders HeadersCore => throw new NotSupportedException();
        public override BinaryData BufferContent(CancellationToken cancellationToken = default) => Content;
        public override ValueTask<BinaryData> BufferContentAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult(Content);
        public override void Dispose() { }
    }
}
