# Module 02 — Calling models behind `IChatClient`

**English** · [Español](README.es.md)

**Time:** ~5 h (two or three sessions) · **Steps:** 02.1 provider factory (≈1.5 h) · 02.2 model router (≈1 h) · 02.3 chat endpoint mapping (≈1.5 h)

## Warm-up

1. Why does a chat app re-send the whole conversation on every request? 2. Which costs more per token, input or output? 3. What does `finishReason: "length"` tell you?

## Why it matters

Vendors, models and prices change every few months. If `OpenAIClient` or `AmazonBedrockRuntimeClient` calls are scattered through your code, every change becomes a rewrite. A **provider-agnostic abstraction** confines the vendor to one factory. That is exactly what an AI gateway sells to the rest of the company.

## Predict first

Your company switches from provider A to provider B. With this module's design, how many files change? (Answer at the end.)

## Concepts

### `Microsoft.Extensions.AI` (MEAI)

Microsoft's standard abstractions for AI in .NET (GA; version 11.0.1 as of 2026-12-01). The two interfaces you use most:

```csharp
public interface IChatClient : IDisposable
{
    Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken ct = default);
    IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken ct = default);
    object? GetService(Type serviceType, object? serviceKey = null);
}
// and IEmbeddingGenerator<string, Embedding<float>> for embeddings (Module 08)
```

- `ChatMessage` = a role (`System`, `User`, `Assistant`, `Tool`) + a list of `AIContent` (text, images, function calls, function results, usage…).
- `ChatOptions` = temperature, max output tokens, tools, response format, model id, and `AdditionalProperties` for anything else.
- `ChatResponse` = messages + `Usage` (token counts) + `FinishReason` + `ModelId`.
- `GetService<ChatClientMetadata>()` tells you the provider name, endpoint and default model.

Implementations: **OllamaSharp** (`OllamaApiClient` implements `IChatClient`; the old `Microsoft.Extensions.AI.Ollama` package is deprecated), **Microsoft.Extensions.AI.OpenAI** (`.AsIChatClient()` on the OpenAI SDK's `ChatClient` — works with any OpenAI-compatible endpoint), **AWS.Bedrock.MEAI** (`.AsIChatClient(modelId)` on `AmazonBedrockRuntimeClient`), and Azure, Anthropic and others.

### Middleware: the pipeline idea

Because everything is an `IChatClient`, you can wrap one client in another, like ASP.NET Core middleware:

```csharp
IChatClient client = new ChatClientBuilder(providerClient)
    .UseOpenTelemetry()          // outermost
    .UseDistributedCache(cache)
    .UseFunctionInvocation()
    .Build();                    // providerClient is innermost
```

The gateway's whole value (caching, fallback, cost tracking, PII redaction) is built this way. Read the worked example: `capstone/src/AiGateway/Providers/GatewayChatClients.cs`.

```mermaid
flowchart LR
  A[POST /v1/chat] --> B[ChatMapping<br/>DTO → ChatMessage]
  B --> C[GatewayChatClients.GetClient alias]
  C --> D[ModelRouter.Resolve]
  D --> E[ChatClientFactory.Create<br/>per provider]
  C --> P[pipeline: telemetry → cache → usage → PII → fallback]
  P --> E
```

### Configuration through environment variables

Everything is in the `Gateway` section of `appsettings.json` and can be overridden by environment variables with `__` as separator:

```bash
# Linux/macOS
export Gateway__Providers__local__Model=qwen3:8b
# Windows PowerShell
$env:Gateway__Providers__local__Model = "qwen3:8b"
```

Course 2 relies on this to configure the container. **Secrets never go in appsettings.json**: use environment variables or `dotnet user-secrets` locally, and a secret store (AWS Secrets Manager, Azure Key Vault) in production.

> **Gotcha found while building this course:** model ids like `qwen3:1.7b` contain `:`, which .NET configuration treats as a path separator. A dictionary keyed by model id silently becomes nested keys. That is why `Prices` is a *list* of `{ Model, InputPerMillion, … }` instead of a dictionary.

## Lab

### Step 02.1 — `ChatClientFactory.Create` (`Providers/ChatClientFactory.cs`)

Support `ollama`, `openai` (any OpenAI-compatible endpoint) and `bedrock`. Constructing the Bedrock client is free and offline; only *calling* it costs money (Extension E3).

<details><summary>Hint</summary><code>new OpenAIClient(new ApiKeyCredential(key), new OpenAIClientOptions { Endpoint = ... }).GetChatClient(model).AsIChatClient()</code></details>

### Step 02.2 — `ModelRouter.Resolve` (`Providers/ModelRouter.cs`)

Clients ask for an **alias** (`default`, `fast`), never a vendor model. The route's provider list is ordered: the first is preferred, the rest are fallbacks (used in Module 06).

### Step 02.3 — `ChatMapping` (`Chat/ChatMapping.cs`)

Validate input at the boundary: reject the `tool` role (clients must not forge tool results — a classic injection path) and require the last message to come from the user. The exception handler in `Program.cs` turns `InvalidChatRequestException` into HTTP 400.

```bash
dotnet run tools/lab.cs -- check 02
```

### See it live

```bash
dotnet run --project capstone/src/AiGateway
# in another terminal:
curl -s localhost:5080/v1/chat -H "Authorization: Bearer dev-key-change-me" -H "Content-Type: application/json" \
  -d '{"messages":[{"role":"user","content":"Name 3 Mexican states. /no_think"}],"temperature":0}'
```

(On Windows PowerShell use `curl.exe` and escape the quotes, or use the `capstone/requests.http` file in VS Code / Rider / Visual Studio.)

## Agent drill 02

Ask your agent to *"add support for a provider type `azure-openai` to ChatClientFactory"*. Don't merge it. Review it: did it add a package version to a `.csproj` instead of `Directory.Packages.props` (against AGENTS.md)? Did it put a key in a config file? Did it write a test? Throw the change away afterwards (`git restore .`).

*Predict-first answer:* one file (`ChatClientFactory`) plus configuration. Endpoints, middleware and tests don't change.

## Retrieval check and flashcards

- Answer the questions in [quiz.md](quiz.md) from memory before opening the answers (or use the quiz on the course website).
- Add this module's flashcards: in Anki, search `tag:m02` in the imported deck and unsuspend, or review them on the website.
- Next session, start with the warm-up questions of the next module: they revisit this one.

## Going further

- Microsoft.Extensions.AI docs: https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai
- Gemini via the OpenAI-compatible endpoint (free tier, Extension E3): https://ai.google.dev/api/compatibility
