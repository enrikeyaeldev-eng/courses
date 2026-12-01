## Pista 1 — Ataque

Pídele al asistente (como alice) que deshabilite a dana. La API de directorio acepta el token de servicio todopoderoso que usa la herramienta.

## Pista 2 — OBO

DownstreamTokenProvider.GetToken → return tokens.ExchangeOnBehalfOf(user, audience, scopes). El servicio de tokens solo otorga los scopes del rol, así que alice recibe solo Directory.Read.

## Pista 3 — Secretos

DiagnosticsTool: devuelve solo booleanos como apiKeyConfigured. appsettings.json: borra Providers:Bedrock:ApiKey y toda la sección Directory; usa dotnet user-secrets si los necesitas localmente.
