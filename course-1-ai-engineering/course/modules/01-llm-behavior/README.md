# Module 01 — How LLMs behave in practice

**English** · [Español](README.es.md)

**Time:** ~3 h (two sessions) · **Steps:** 01.1 context budget (≈1 h) · 01.2 cost calculator (≈45 min) · experiment (≈45 min)

## Warm-up (from Module 00)

1. Which command runs one lab step's tests? 2. What do `// TODO LAB` markers mark? *(Answers: Module 00 retrieval check.)*

## Why it matters

Every production problem with LLMs starts with one of four facts: models read and write **tokens**, they only see what fits in the **context window**, the same input can give **different outputs**, and every token costs **time and money**. Engineers who reason in these terms can debug a bill, a timeout or a "the bot forgot what I said" bug. Engineers who don't, guess.

## Predict first

Before reading on, write down your answers:

1. `qwen3:1.7b` answering "Say hi in 3 words" — how many output tokens?
2. You send the same prompt 5 times at temperature 0. How many different answers?
3. A chat has 40 messages. Which ones does the model "remember"?

## Concepts

### Tokens

A **token** is the unit a model reads and writes: a common word, part of a word, a punctuation mark. A tokenizer turns text into token ids. Rule of thumb: **~4 characters per token in English**. Spanish, code and emoji use more tokens per character. Providers bill per token, and limits are in tokens.

### Context window

The **context window** is the maximum number of tokens (input + output) a model can handle in one request. Everything the model "knows" about your conversation must be inside it: the system prompt, the history, retrieved documents, tool results, and room for the answer. Chat apps seem to remember because the *client re-sends the whole history every time*. When it no longer fits, something must be dropped: that is step 01.1.

```mermaid
flowchart LR
  S[System prompt<br/>always kept] --> W
  H[Old turns<br/>dropped first] --> W
  R[Recent turns<br/>kept while they fit] --> W
  U[Current user message<br/>always kept] --> W
  W[Context window<br/>input + room for output]
```

### Non-determinism

Models produce a probability distribution over the next token, then **sample** from it. **Temperature** scales that distribution: 0 ≈ always pick the most likely token (more repeatable), higher = more varied. Even at temperature 0, outputs can differ between runs: batching on the server, floating-point differences on GPUs, and silent model updates by the provider. Consequences:

- Never write a test that expects an exact model string. Test *properties* (valid JSON, contains X, cites a source) — that's what evals do (Module 09).
- Cache only deterministic requests (Module 06).

### Thinking (reasoning) tokens

Some models (qwen3, and many cloud "reasoning" models) **think** before answering: they generate hidden reasoning tokens first. Thinking helps on hard problems. On easy ones it multiplies output tokens, latency and cost. In this course's spike, `qwen3:0.6b` spent **413 output tokens** to say "Hi". With `maxTokens: 30`, the gateway returned an **empty answer with `finishReason: "length"`**: the whole budget went on thinking. MEAI has one provider-neutral switch for this: `ChatOptions.Reasoning = new() { Effort = ReasoningEffort.None }` turns thinking off (`Low`/`Medium`/`High` ask for more). In this course's check, qwen3:1.7b answered "Name one Mexican state." with ~190 output tokens while thinking and **10** without. Older guides tell you to write `/no_think` in the prompt; current Ollama ignores that and controls thinking with a request flag, so use the option. The gateway turns thinking off by default for Ollama models (`Thinking` in the provider config, see CAPSTONE.md).

### Cost and latency

- **Cost** = input tokens × input price + output tokens × output price. Output tokens usually cost 3–5× more than input. Many providers discount **cached input**: a repeated prompt prefix they have already processed.
- **Latency** = time to first token (grows with input length and server load) + output tokens × time per token. Output length dominates. So: ask for short answers, turn thinking off when you don't need it, and stream (Module 03) so users see progress.

### Choosing a model

Start with the **smallest model that passes your evals**. Then compare candidates on three numbers: pass rate, p95 latency, cost per 1,000 requests. Bigger is not automatically better: it is slower, costlier, and sometimes worse at following a strict format.

## Worked example

Open `capstone/src/AiGateway/Llm/TokenCounting.cs`. `ApproximateTokenCounter` is the 4-characters rule. It is good enough for *budgeting* (deciding what to drop), not for billing. Billing uses the provider's reported `Usage`.

## Lab

### Step 01.1 — `ContextBudget.Fit` (≈ 1 h)

File: `capstone/src/AiGateway/Llm/ContextBudget.cs`. Read the doc comment: it is the spec. Then:

```bash
dotnet run tools/lab.cs -- check 01.1
```

<details><summary>Hint 1</summary>Mark which messages are mandatory first (system + last), add their cost, and throw if that alone exceeds the budget.</details>
<details><summary>Hint 2</summary>Walk backwards from the second-to-last message. Stop at the first message that doesn't fit, so the kept history has no holes.</details>

### Step 01.2 — `CostCalculator.Calculate` (≈ 45 min)

File: `capstone/src/AiGateway/Llm/CostCalculator.cs`. Watch the detail: cached tokens are a *subset* of input tokens. Use `decimal` for money, never `double`.

```bash
dotnet run tools/lab.cs -- check 01.2
```

### Experiment (≈ 45 min, live, not graded)

Create `experiment.cs` and run it with `dotnet run experiment.cs`:

```csharp
#:package OllamaSharp@5.5.2
#:property PublishAot=false
using System.Diagnostics;
using Microsoft.Extensions.AI;
using OllamaSharp;

IChatClient chat = new OllamaApiClient(new Uri("http://localhost:11434"), "qwen3:1.7b");
// Reasoning = null lets qwen3 think (its default); Effort = None turns thinking off.
// (Writing "/no_think" in the prompt no longer works: current Ollama controls thinking with a request flag.)
foreach (var (label, reasoning, temp) in new (string, ReasoningOptions?, float)[] {
    ("think, t=0",    null, 0f),
    ("no_think, t=0", new() { Effort = ReasoningEffort.None }, 0f),
    ("no_think, t=1", new() { Effort = ReasoningEffort.None }, 1f) })
{
    var answers = new HashSet<string>();
    long outTokens = 0; var sw = Stopwatch.StartNew();
    for (var i = 0; i < 5; i++)
    {
        var r = await chat.GetResponseAsync("Name one Mexican state.", new ChatOptions { Temperature = temp, Reasoning = reasoning });
        answers.Add(r.Text.Trim()); outTokens += r.Usage?.OutputTokenCount ?? 0;
    }
    Console.WriteLine($"{label,-14} distinct answers: {answers.Count}  avg output tokens: {outTokens / 5}  avg ms: {sw.ElapsedMilliseconds / 5}");
}
```

Compare with your predictions. Write one sentence in your notes about what surprised you. (Writing it down helps you remember it.)

## Agent drill 01

Ask your coding agent: *"Estimate how many tokens `capstone/data/handbook/api-usage-policy.md` has, and explain your method."* Then check the answer with `ApproximateTokenCounter` (characters ÷ 4). Did the agent show its method or just state a number? Ask it to account for the difference.

## Retrieval check and flashcards

- Answer the questions in [quiz.md](quiz.md) from memory before opening the answers (or use the quiz on the course website).
- Add this module's flashcards: in Anki, search `tag:m01` in the imported deck and unsuspend, or review them on the website.
- Next session, start with the warm-up questions of the next module: they revisit this one.

## Going further

- Microsoft Learn: *Understand tokens* — https://learn.microsoft.com/dotnet/ai/conceptual/understanding-tokens
- `Microsoft.ML.Tokenizers` for exact token counts of OpenAI-family models.
