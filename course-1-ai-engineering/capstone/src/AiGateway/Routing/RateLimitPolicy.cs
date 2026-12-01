using System.Threading.RateLimiting;
using AiGateway.Configuration;

namespace AiGateway.Routing;

/// <summary>
/// Module 06. Per-client rate limiting with ASP.NET Core's built-in rate limiter (System.Threading.RateLimiting).
/// A token bucket allows short bursts but limits the average rate.
/// </summary>
public static class RateLimitPolicy
{
    public const string PolicyName = "per-client";

    /// <summary>
    /// Returns the rate-limit partition for one request.
    /// - client == null (should not happen behind authentication): a token bucket with 1 token, partition key "anonymous".
    /// - Otherwise a token bucket keyed by client.Id:
    ///     TokenLimit        = client.RequestsPerMinute (the burst size)
    ///     TokensPerPeriod   = max(1, RequestsPerMinute / 6)
    ///     ReplenishmentPeriod = 10 seconds, AutoReplenishment = true, QueueLimit = 0 (reject, don't queue).
    /// </summary>
    public static RateLimitPartition<string> GetPartition(ClientOptions? client)
    {
        // TODO LAB 06.2: build the token-bucket partition.
        return RateLimitPartition.GetNoLimiter(client?.Id ?? "anonymous"); // no limit yet
    }
}
