using System.Runtime.CompilerServices;
using AiGateway.Llm;
using Microsoft.Extensions.AI;

namespace AiGateway.Observability;

/// <summary>
/// Module 07. Middleware that records tokens and cost for every *real* model call
/// (it sits inside the cache in the pipeline, so cache hits cost nothing).
/// A <see cref="DelegatingChatClient"/> passes everything to the inner client unless you override it.
/// </summary>
public sealed class UsageTrackingChatClient(IChatClient inner, IUsageStore store, CostCalculator costs, TimeProvider? time = null)
    : DelegatingChatClient(inner)
{
    private readonly TimeProvider _time = time ?? TimeProvider.System;

    /// <summary>
    /// After the inner call: record a <see cref="UsageRecord"/> with
    ///  - the client id from <see cref="ClientContext.GetClientId"/>,
    ///  - Model = response.ModelId, or the inner client's <see cref="ChatClientMetadata.DefaultModelId"/>, or "unknown",
    ///  - input/output tokens (missing = 0) and the cost from <paramref name="costs"/>,
    /// and add the same numbers to <see cref="GatewayTelemetry.Tokens"/> (tags: client, model, direction=input|output)
    /// and <see cref="GatewayTelemetry.CostUsd"/> (tags: client, model; only when the cost is known).
    /// </summary>
    public override async Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var response = await base.GetResponseAsync(messages, options, cancellationToken);
        // >>> LAB 07.1: record the response's usage.
        Record(response, options);
        // === STARTER
        // // Nothing is recorded yet.
        // <<< LAB 07.1
        return response;
    }

    /// <summary>
    /// Streaming: pass every update through unchanged, keep a copy, and when the stream ends
    /// combine them with <c>updates.ToChatResponse()</c> and record usage exactly like above.
    /// </summary>
    public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var seen = new List<ChatResponseUpdate>();
        await foreach (var update in base.GetStreamingResponseAsync(messages, options, cancellationToken))
        {
            seen.Add(update);
            yield return update;
        }
        // >>> LAB 07.1: combine the updates and record usage.
        Record(seen.ToChatResponse(), options);
        // === STARTER
        // // Nothing is recorded yet.
        // <<< LAB 07.1
    }

    private void Record(ChatResponse response, ChatOptions? options)
    {
        // >>> LAB 07.1: build the UsageRecord, store it, and update the two counters.
        var clientId = ClientContext.GetClientId(options);
        var model = response.ModelId ?? this.GetService<ChatClientMetadata>()?.DefaultModelId ?? "unknown";
        long input = response.Usage?.InputTokenCount ?? 0;
        long output = response.Usage?.OutputTokenCount ?? 0;
        var cost = costs.Calculate(model, response.Usage);

        store.Record(new UsageRecord(_time.GetUtcNow(), clientId, model, input, output, cost));

        var clientTag = new KeyValuePair<string, object?>("client", clientId);
        var modelTag = new KeyValuePair<string, object?>("model", model);
        GatewayTelemetry.Tokens.Add(input, clientTag, modelTag, new("direction", "input"));
        GatewayTelemetry.Tokens.Add(output, clientTag, modelTag, new("direction", "output"));
        if (cost is { } c) GatewayTelemetry.CostUsd.Add((double)c, clientTag, modelTag);
        // === STARTER
        // throw new NotImplementedException("LAB 07.1");
        // <<< LAB 07.1
    }
}
