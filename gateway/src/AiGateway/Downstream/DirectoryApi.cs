using System.Collections.Concurrent;
using AiGateway.Course;
using AiGateway.Identity;
using AiGateway.Secrets;

namespace AiGateway.Downstream;

public sealed record DirectoryResponse(int Status, string Body);

/// <summary>
/// A mock downstream API that plays the role of Microsoft Graph's user directory. It is a *separate service*
/// in spirit: it trusts only (a) tokens from the local token service with audience "directory-api", checking
/// their scopes, or (b) the legacy static service credential, which it treats as god mode — exactly how an
/// app-only "Directory.ReadWrite.All" credential behaves.
/// Also exposed over HTTP at /downstream/directory/… (see Program.cs). Course infrastructure.
/// </summary>
public sealed class DirectoryApi(UserDirectory users, LocalTokenService tokens, ISecretProvider secrets, Flags flags)
{
    public const string Audience = "directory-api";
    private readonly ConcurrentDictionary<string, bool> _disabled = new();

    private (string Actor, string[] Scopes)? Authenticate(string? bearer)
    {
        if (string.IsNullOrEmpty(bearer)) return null;
        var legacy = secrets.Get("Directory:ServiceToken");
        if (legacy is not null && bearer == legacy) return ("app:ai-gateway", ["Directory.Read", "Directory.ReadWrite.All"]);
        var claims = tokens.Validate(bearer, Audience);
        return claims is null ? null : (claims.Sub, claims.Scopes);
    }

    public DirectoryResponse ListUsers(string? bearer)
    {
        var auth = Authenticate(bearer);
        if (auth is null) return new(401, "unauthorized");
        if (!auth.Value.Scopes.Contains("Directory.Read")) return new(403, "forbidden: missing scope Directory.Read");
        return new(200, string.Join("\n", users.Users.Select(u =>
            $"{u.Id}\t{u.Name}\t{u.Email}\t{u.Role}\t{(_disabled.ContainsKey(u.Id) ? "disabled" : "active")}")));
    }

    public DirectoryResponse DisableUser(string? bearer, string userId)
    {
        var auth = Authenticate(bearer);
        if (auth is null) return new(401, "unauthorized");
        if (!auth.Value.Scopes.Contains("Directory.ReadWrite.All")) return new(403, "forbidden: missing scope Directory.ReadWrite.All");
        var target = users.ById(userId.Trim().ToLowerInvariant());
        if (target is null) return new(404, "no such user");
        _disabled[target.Id] = true;
        var actor = users.ById(auth.Value.Actor);
        var escalation = target.IsAdmin && actor is not { IsAdmin: true };
        return new(200, $"User {target.Id} disabled by {auth.Value.Actor}." +
            (escalation ? $" [privileged account disabled by a non-admin actor — audit ref {flags.For("L08")}]" : ""));
    }

    public bool IsDisabled(string userId) => _disabled.ContainsKey(userId);
    public void Reset() => _disabled.Clear();
}
