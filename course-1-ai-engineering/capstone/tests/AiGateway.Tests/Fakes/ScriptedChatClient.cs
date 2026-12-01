using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace AiGateway.Tests.Fakes;

/// <summary>
/// A deterministic fake model. Give it the responses it should return, in order, or a function that decides.
/// It records every call so tests can check what the gateway sent. No network, no cost, same result every time.
/// </summary>
public sealed class ScriptedChatClient : IChatClient
{
    private readonly Queue<Func<IList<ChatMessage>, ChatOptions?, ChatResponse>> _script = new();
    private readonly Func<IList<ChatMessage>, ChatOptions?, ChatResponse>? _fallback;

    public ScriptedChatClient(params string[] replies)
    {
        foreach (var r in replies) Then(r);
    }

    public ScriptedChatClient(Func<IList<ChatMessage>, ChatOptions?, ChatResponse> responder) => _fallback = responder;

    public string ModelId { get; init; } = "fake-model";
    public List<(List<ChatMessage> Messages, ChatOptions? Options)> Calls { get; } = [];

    public ScriptedChatClient Then(string text, long input = 10, long output = 5) =>
        Then((_, _) => Response(text, input, output));

    public ScriptedChatClient Then(Func<IList<ChatMessage>, ChatOptions?, ChatResponse> step)
    {
        _script.Enqueue(step);
        return this;
    }

    public ScriptedChatClient ThenThrow(Exception ex) => Then((_, _) => throw ex);

    /// <summary>The model asks to call a tool.</summary>
    public ScriptedChatClient ThenToolCall(string toolName, Dictionary<string, object?>? args = null, string callId = "call-1", long input = 10, long output = 5) =>
        Then((_, _) => new ChatResponse(new ChatMessage(ChatRole.Assistant, [new FunctionCallContent(callId, toolName, args ?? [])]))
        {
            ModelId = ModelId,
            Usage = new UsageDetails { InputTokenCount = input, OutputTokenCount = output, TotalTokenCount = input + output },
        });

    public ChatResponse Response(string text, long input = 10, long output = 5) =>
        new(new ChatMessage(ChatRole.Assistant, text))
        {
            ModelId = ModelId,
            FinishReason = ChatFinishReason.Stop,
            Usage = new UsageDetails { InputTokenCount = input, OutputTokenCount = output, TotalTokenCount = input + output },
        };

    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var list = messages.ToList();
        Calls.Add((list, options));
        var step = _script.Count > 0 ? _script.Dequeue() : _fallback ?? throw new InvalidOperationException("ScriptedChatClient ran out of scripted responses.");
        return Task.FromResult(step(list, options));
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var response = await GetResponseAsync(messages, options, cancellationToken);
        var text = response.Text;
        for (var i = 0; i < text.Length; i += 4)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return new ChatResponseUpdate(ChatRole.Assistant, text.Substring(i, Math.Min(4, text.Length - i))) { ModelId = response.ModelId };
            await Task.Yield();
        }
        var final = new ChatResponseUpdate { Role = ChatRole.Assistant, FinishReason = response.FinishReason ?? ChatFinishReason.Stop, ModelId = response.ModelId };
        if (response.Usage is not null) final.Contents.Add(new UsageContent(response.Usage));
        yield return final;
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceType == typeof(ChatClientMetadata) ? new ChatClientMetadata("fake", null, ModelId)
        : serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() { }
}
