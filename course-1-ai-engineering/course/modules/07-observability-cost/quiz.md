**English** · [Español](quiz.es.md)

# Retrieval check

Answer each question **from memory, out loud or on paper**, before opening the answer. Getting it wrong first and then checking is what makes it stick.

**1. Why does usage tracking sit inside the cache in the pipeline?**

- A) So cache hits aren't billed
- B) So it runs first
- C) It doesn't matter

<details><summary>Answer</summary>

A) So cache hits aren't billed — Only real provider calls cost money.
</details>

**2. Three pillars of observability?**

<details><summary>Answer</summary>

Traces, metrics, logs (correlated by trace id).
</details>

**3. Safe default for recording prompt/response text in traces?**

- A) On, for debugging
- B) Off; enable temporarily in development only
- C) On in production only

<details><summary>Answer</summary>

B) Off; enable temporarily in development only — Traces are long-lived and widely readable; prompts contain personal data.
</details>

**4. What is the status of the OpenTelemetry GenAI semantic conventions (late 2026)?**

- A) Stable
- B) Development (not stable), moved to their own repo in 2026
- C) Deprecated

<details><summary>Answer</summary>

B) Development (not stable), moved to their own repo in 2026 — Pin dashboards to the version you tested.
</details>

**5. Where should API keys live locally and in production?**

<details><summary>Answer</summary>

Locally: environment variables or dotnet user-secrets. Production: a secret store (AWS Secrets Manager / Azure Key Vault). Never in appsettings or Git.
</details>

[Back to the module](README.md)
