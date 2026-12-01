using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace AiGateway.Identity;

/// <summary>Claims inside a token issued by the local token service.</summary>
public sealed record TokenClaims(string Sub, string Tenant, string Aud, string[] Scopes, long Exp)
{
    public bool HasScope(string s) => Scopes.Contains(s);
}

/// <summary>
/// A tiny local stand-in for an OAuth 2.x authorization server (think: Microsoft Entra ID).
/// It issues short-lived, audience-bound, scoped tokens (HMAC-signed JSON, like a minimal JWT).
///
/// Two flows matter for the course:
///  * IssueForUser   — a client asks for a token for a given audience (resource) and scopes.
///  * ExchangeOnBehalfOf — the gateway exchanges the *user's* identity for a downstream token that
///    carries only the scopes that user is allowed (the "On-Behalf-Of" / RFC 8693 token-exchange idea).
///
/// Allowed scopes per role are configured in appsettings.json → "TokenService:RoleScopes".
/// </summary>
public sealed class LocalTokenService
{
    private readonly byte[] _key;
    private readonly IConfiguration _config;
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

    public LocalTokenService(IConfiguration config)
    {
        _config = config;
        // Signing key: derived per process start, never configured, never logged.
        _key = RandomNumberGenerator.GetBytes(32);
    }

    public string[] AllowedScopes(GatewayUser user, string audience) =>
        (_config[$"TokenService:RoleScopes:{user.Role}:{audience}"] ?? "")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

    /// <summary>Issues a token for `audience` with the intersection of requested and allowed scopes.</summary>
    public string IssueForUser(GatewayUser user, string audience, IEnumerable<string> requestedScopes)
    {
        var allowed = AllowedScopes(user, audience);
        var granted = requestedScopes.Where(allowed.Contains).Distinct().ToArray();
        return Sign(new TokenClaims(user.Id, user.Tenant, audience, granted,
            DateTimeOffset.UtcNow.Add(Lifetime).ToUnixTimeSeconds()));
    }

    /// <summary>On-Behalf-Of style exchange: same as IssueForUser, but named for what it means.</summary>
    public string ExchangeOnBehalfOf(GatewayUser user, string downstreamAudience, IEnumerable<string> scopes) =>
        IssueForUser(user, downstreamAudience, scopes);

    public string Sign(TokenClaims claims)
    {
        var payload = B64(JsonSerializer.SerializeToUtf8Bytes(claims));
        var sig = B64(HMACSHA256.HashData(_key, Encoding.ASCII.GetBytes(payload)));
        return $"lt.{payload}.{sig}";
    }

    /// <summary>Validates signature, expiry and audience. Returns null if invalid.</summary>
    public TokenClaims? Validate(string token, string expectedAudience)
    {
        var parts = token.Split('.');
        if (parts.Length != 3 || parts[0] != "lt") return null;
        var expected = B64(HMACSHA256.HashData(_key, Encoding.ASCII.GetBytes(parts[1])));
        if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(expected), Encoding.ASCII.GetBytes(parts[2]))) return null;
        var claims = JsonSerializer.Deserialize<TokenClaims>(UnB64(parts[1]));
        if (claims is null || claims.Exp < DateTimeOffset.UtcNow.ToUnixTimeSeconds()) return null;
        return claims.Aud == expectedAudience ? claims : null;
    }

    private static string B64(byte[] b) => Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    private static byte[] UnB64(string s)
    {
        s = s.Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(s.PadRight(s.Length + (4 - s.Length % 4) % 4, '='));
    }
}

/// <summary>Options for the "LocalToken" authentication scheme: which audience this resource expects.</summary>
public sealed class LocalTokenAuthOptions : AuthenticationSchemeOptions
{
    public string Audience { get; set; } = "";
}

/// <summary>Authenticates requests carrying a local-token-service token for a specific audience.</summary>
public sealed class LocalTokenAuthHandler(
    IOptionsMonitor<LocalTokenAuthOptions> options, ILoggerFactory logger, UrlEncoder encoder, LocalTokenService tokens)
    : AuthenticationHandler<LocalTokenAuthOptions>(options, logger, encoder)
{
    public const string Scheme = "LocalToken";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header = Request.Headers.Authorization.ToString();
        if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)) return Task.FromResult(AuthenticateResult.NoResult());
        var claims = tokens.Validate(header["Bearer ".Length..].Trim(), Options.Audience);
        if (claims is null) return Task.FromResult(AuthenticateResult.Fail("invalid token or wrong audience"));
        var identity = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.NameIdentifier, claims.Sub), new Claim("tenant", claims.Tenant), new Claim("aud", claims.Aud) }
                .Concat(claims.Scopes.Select(s => new Claim("scp", s))), Scheme);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme)));
    }
}
