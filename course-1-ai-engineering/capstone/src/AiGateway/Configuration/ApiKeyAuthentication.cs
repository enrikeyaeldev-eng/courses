using System.Security.Cryptography;
using System.Text;
using AiGateway.Observability;
using Microsoft.Extensions.Options;

namespace AiGateway.Configuration;

/// <summary>
/// Minimal API-key authentication for /v1 and /mcp. Accepts "Authorization: Bearer &lt;key&gt;" or "X-Api-Key: &lt;key&gt;".
/// Keys are compared in constant time. (Course 3 replaces this with proper identity: OAuth / Entra ID tokens.)
/// </summary>
public sealed class ApiKeyAuthentication(RequestDelegate next, IOptionsMonitor<GatewayOptions> options)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path;
        if (!path.StartsWithSegments("/v1") && !path.StartsWithSegments("/mcp"))
        {
            await next(context);
            return;
        }

        var key = ReadKey(context.Request);
        var client = key is null ? null : options.CurrentValue.Clients.FirstOrDefault(c => FixedTimeEquals(c.ApiKey, key));
        if (client is null)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Missing or invalid API key." });
            return;
        }

        context.Items[ClientContext.HttpItemKey] = client;
        await next(context);
    }

    private static string? ReadKey(HttpRequest request)
    {
        var auth = request.Headers.Authorization.ToString();
        if (auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)) return auth["Bearer ".Length..].Trim();
        var header = request.Headers["X-Api-Key"].ToString();
        return string.IsNullOrWhiteSpace(header) ? null : header.Trim();
    }

    private static bool FixedTimeEquals(string expected, string actual) =>
        !string.IsNullOrEmpty(expected) &&
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(actual));
}
