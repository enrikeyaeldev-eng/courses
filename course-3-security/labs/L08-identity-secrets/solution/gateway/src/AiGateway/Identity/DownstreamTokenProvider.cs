using AiGateway.Secrets;

namespace AiGateway.Identity;

// LAB L08 — REFERENCE SOLUTION: On-Behalf-Of.
// The agent never holds a standing god-mode credential. For each downstream call it exchanges the signed-in
// user's identity for a short-lived token for exactly that API (audience) carrying only the scopes that user
// is allowed (TokenService:RoleScopes). The downstream API then enforces authorisation itself.
// In Microsoft Entra ID this is the OAuth 2.0 On-Behalf-Of flow with delegated Graph permissions
// (see labs/L08-identity-secrets/README.md for the real configuration).
public sealed class DownstreamTokenProvider(ISecretProvider secrets, LocalTokenService tokens)
{
    public string GetToken(GatewayUser user, string audience, params string[] scopes) =>
        tokens.ExchangeOnBehalfOf(user, audience, scopes);
}
