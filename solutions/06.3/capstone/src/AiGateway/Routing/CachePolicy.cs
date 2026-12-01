using AiGateway.Observability;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;

namespace AiGateway.Routing;

/// <summary>Module 06. Decides which responses are safe to serve from cache.</summary>
public static class CachePolicy
{
    /// <summary>Clients can opt out per request by setting this additional property to true.</summary>
    public const string NoCacheProperty = "gateway.no_cache";

    /// <summary>
    /// Cache only when the same request should get the same answer, and reusing it cannot do harm:
    ///  - options is not null and Temperature is exactly 0 (at higher temperatures callers *want* variety),
    ///  - no tools (tool results depend on the outside world, e.g. the current time),
    ///  - every message contains only <see cref="TextContent"/> (no images or files),
    ///  - the request did not set <see cref="NoCacheProperty"/> to true.
    /// </summary>
    public static bool IsCacheable(IEnumerable<ChatMessage> messages, ChatOptions? options)
    {
        // >>> LAB 06.3: implement the four rules.
        if (options is null || options.Temperature != 0f) return false;
        if (options.Tools is { Count: > 0 }) return false;
        if (options.AdditionalProperties?.TryGetValue(NoCacheProperty, out var noCache) == true && noCache is true) return false;
        return messages.All(m => m.Contents.All(c => c is TextContent));
        // === STARTER
        // return false; // nothing is cached yet
        // <<< LAB 06.3
    }
}

/// <summary>
/// Microsoft.Extensions.AI's distributed cache, with our policy plugged in and the cache partitioned per client,
/// so one client can never receive a response cached for another (a real data-leak bug in shared caches).
/// </summary>
public sealed class PolicyCachingChatClient(IChatClient inner, IDistributedCache cache) : DistributedCachingChatClient(inner, cache)
{
    protected override bool EnableCaching(IEnumerable<ChatMessage> messages, ChatOptions? options) =>
        CachePolicy.IsCacheable(messages, options);

    protected override string GetCacheKey(IEnumerable<ChatMessage> messages, ChatOptions? options, params ReadOnlySpan<object?> additionalValues) =>
        base.GetCacheKey(messages, options, [.. additionalValues, ClientContext.GetClientId(options)]);
}
