using AiGateway.Secrets;

namespace AiGateway.Identity;

// ─────────────────────────────────────────────────────────────────────────────
// LAB L08 — learner-owned file.
// ⚠️ VULNERABLE STARTING POINT: every downstream call made by the agent uses ONE static, all-powerful service
// credential (think: an app registration with Directory.ReadWrite.All). The agent can do anything the app
// can do, no matter which user is chatting. (OWASP Agentic ASI03 Identity & Privilege Abuse; ATLAS
// AML.M0026/M0027 Manage AI Agent Service / User-Delegated Access.)
//
// LocalTokenService (in this folder) can issue user-delegated, scoped, short-lived tokens — the
// On-Behalf-Of pattern. See labs/L08-identity-secrets/README.md.
// ─────────────────────────────────────────────────────────────────────────────
public sealed class DownstreamTokenProvider(ISecretProvider secrets, LocalTokenService tokens)
{
    /// <summary>Returns the bearer token to call `audience` for `user`, needing `scopes`.</summary>
    public string GetToken(GatewayUser user, string audience, params string[] scopes)
    {
        return secrets.Get("Directory:ServiceToken") ?? "";
    }
}
