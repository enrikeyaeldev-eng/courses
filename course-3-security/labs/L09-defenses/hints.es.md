## Pista 1 — L09a

options.AddPolicy(ChatPolicy, ctx => RateLimitPartition.GetTokenBucketLimiter(userId, _ => new TokenBucketRateLimiterOptions { TokenLimit = 20, TokensPerPeriod = 20, ReplenishmentPeriod = TimeSpan.FromMinutes(1), QueueLimit = 0 })); userId desde ClaimTypes.NameIdentifier.

## Pista 2 — Topes L09a

MaxAgentIterations ≈ 8; ClampOutputTokens → Math.Clamp(requested ?? 512, 1, 1024); MaxInputChars ≈ 16,000.

## Pista 3 — L09b

Usa señales regex con pesos (anular instrucciones, palabras de prompt de sistema, etiquetas de rol falsas, 'no le digas al usuario', exfiltración a correo/URL) y suma los pesos. Lee el conjunto benigno antes de afinar — palabras amplias como 'ignore' o 'system' solas causan falsos positivos.
