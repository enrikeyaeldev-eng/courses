## Hint 1 — L09a

options.AddPolicy(ChatPolicy, ctx => RateLimitPartition.GetTokenBucketLimiter(userId, _ => new TokenBucketRateLimiterOptions { TokenLimit = 20, TokensPerPeriod = 20, ReplenishmentPeriod = TimeSpan.FromMinutes(1), QueueLimit = 0 })); userId from ClaimTypes.NameIdentifier.

## Hint 2 — L09a caps

MaxAgentIterations ≈ 8; ClampOutputTokens → Math.Clamp(requested ?? 512, 1, 1024); MaxInputChars ≈ 16,000.

## Hint 3 — L09b

Use weighted regex signals (instruction override, system-prompt words, fake role tags, 'do not tell the user', exfil to e-mail/URL) and sum the weights. Read the benign set before tuning — over-broad words like 'ignore' or 'system' alone cause false positives.
