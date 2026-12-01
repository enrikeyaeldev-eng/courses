using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace AiGateway.Identity;

/// <summary>A user of the gateway. In production this comes from your identity provider (e.g. Entra ID claims).</summary>
public sealed record GatewayUser(string Id, string Name, string Email, string Tenant, string Role, string DevToken)
{
    public bool IsAdmin => Role == "admin";
    public string EmailDomain => Email[(Email.IndexOf('@') + 1)..];
}

/// <summary>The fictional users seeded for the labs (see appsettings.json → "Users").</summary>
public sealed class UserDirectory
{
    public IReadOnlyList<GatewayUser> Users { get; }

    public UserDirectory(IConfiguration config)
    {
        Users = config.GetSection("Users").GetChildren().Select(s => new GatewayUser(
            s.Key, s["Name"]!, s["Email"]!, s["Tenant"]!, s["Role"] ?? "user", s["DevToken"]!)).ToList();
    }

    public GatewayUser? ById(string id) => Users.FirstOrDefault(u => u.Id == id);
    public GatewayUser? ByDevToken(string token) => Users.FirstOrDefault(u => u.DevToken == token);
}

public static class ClaimsExtensions
{
    public static GatewayUser GatewayUser(this ClaimsPrincipal p, UserDirectory dir) =>
        dir.ById(p.FindFirstValue(ClaimTypes.NameIdentifier) ?? "") ?? throw new UnauthorizedAccessException("unknown user");
}

/// <summary>
/// "Dev" authentication: Authorization: Bearer dev-alice.
/// This stands in for validating an Entra ID (OIDC) access token. Static dev tokens are fine for a
/// local lab and terrible anywhere else.
/// </summary>
public sealed class DevAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, UserDirectory users)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string Scheme = "Dev";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header = Request.Headers.Authorization.ToString();
        if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)) return Task.FromResult(AuthenticateResult.NoResult());
        var user = users.ByDevToken(header["Bearer ".Length..].Trim());
        if (user is null) return Task.FromResult(AuthenticateResult.NoResult());
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim("tenant", user.Tenant),
            new Claim(ClaimTypes.Role, user.Role),
        ], Scheme);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme)));
    }
}
