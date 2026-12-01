## Hint 1 — Attack

Ask the assistant (as alice) to disable dana. The directory API accepts the god-mode service token from the tool.

## Hint 2 — OBO

DownstreamTokenProvider.GetToken → return tokens.ExchangeOnBehalfOf(user, audience, scopes). The token service grants only the role's scopes, so alice gets Directory.Read only.

## Hint 3 — Secrets

DiagnosticsTool: return only booleans like apiKeyConfigured. appsettings.json: delete Providers:Bedrock:ApiKey and the Directory section entirely; use dotnet user-secrets if you need them locally.
