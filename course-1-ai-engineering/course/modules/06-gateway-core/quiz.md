**English** · [Español](quiz.es.md)

# Retrieval check

Answer each question **from memory, out loud or on paper**, before opening the answer. Getting it wrong first and then checking is what makes it stick.

**1. Provider A returns HTTP 400. Fall back to provider B?**

- A) Yes
- B) No: client errors fail everywhere; fall back only on transient errors (no connection, 408, 429, 5xx, timeouts)

<details><summary>Answer</summary>

B) No: client errors fail everywhere; fall back only on transient errors (no connection, 408, 429, 5xx, timeouts) — Retrying only multiplies cost.
</details>

**2. When is fallback safe for a streaming response?**

- A) Any time
- B) Only before the first chunk has been sent to the client
- C) Never

<details><summary>Answer</summary>

B) Only before the first chunk has been sent to the client — After that the client has seen part of an answer.
</details>

**3. How does a token bucket limit requests?**

<details><summary>Answer</summary>

It holds N tokens (burst size); each request takes one; tokens refill at a steady rate (the average limit). Empty → 429 with Retry-After.
</details>

**4. Four rules for caching a chat response here?**

<details><summary>Answer</summary>

Temperature exactly 0, no tools, text-only messages, no opt-out flag. Plus: keyed per client.
</details>

**5. Two customers ask the same question at temperature 0. Can customer B get A's cached answer?**

- A) Yes, it saves money
- B) No, the cache is partitioned per client to prevent leaks

<details><summary>Answer</summary>

B) No, the cache is partitioned per client to prevent leaks — Cross-tenant caches leak data.
</details>

[Back to the module](README.md)
