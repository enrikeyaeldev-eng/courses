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
        // >>> LAB 06.2: build the token-bucket partition.
        if (client is null)
            return RateLimitPartition.GetTokenBucketLimiter("anonymous", _ => Bucket(1));
        return RateLimitPartition.GetTokenBucketLimiter(client.Id, _ => Bucket(client.RequestsPerMinute));

        static TokenBucketRateLimiterOptions Bucket(int perMinute) => new()
        {
            TokenLimit = Math.Max(1, perMinute),
            TokensPerPeriod = Math.Max(1, perMinute / 6),
            ReplenishmentPeriod = TimeSpan.FromSeconds(10),
            AutoReplenishment = true,
            QueueLimit = 0,
        };
        // === STARTER
        // return RateLimitPartition.GetNoLimiter(client?.Id ?? "anonymous"); // no limit yet
        // <<< LAB 06.2
    }
}
