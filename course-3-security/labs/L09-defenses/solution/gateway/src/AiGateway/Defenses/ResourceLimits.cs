using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace AiGateway.Defenses;

// LAB L09a — REFERENCE SOLUTION: bound every dimension of cost.
//  * per-user rate limit (token bucket), partitioned by authenticated user — one noisy user can't starve others
//  * server-side cap on output tokens, input size and agent iterations
public static class ResourceLimits
{
    public const string ChatPolicy = "chat";

    public static int MaxAgentIterations => 8;

    public static int ClampOutputTokens(int? requested) => Math.Clamp(requested ?? 512, 1, 1024);

    public static int MaxInputChars => 16_000;

    public static void Configure(RateLimiterOptions options)
    {
        options.AddPolicy(ChatPolicy, ctx =>
        {
            var user = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? ctx.Connection.RemoteIpAddress?.ToString() ?? "anonymous";
            return RateLimitPartition.GetTokenBucketLimiter(user, _ => new TokenBucketRateLimiterOptions
            {
                TokenLimit = 20,
                TokensPerPeriod = 20,
                ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true,
            });
        });
    }
}
