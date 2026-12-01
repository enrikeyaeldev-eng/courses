# Module 04 — Tool calling and the agent loop

**English** · [Español](README.es.md)

**Time:** ~4 h (two sessions) · **Steps:** 04.1 tool allowlist (≈45 min) · 04.2 the loop by hand (≈2.5 h)

## Warm-up

1. What does a JSON schema guarantee, and what doesn't it? 2. Why must an SSE endpoint flush after each event? 3. Name two parts of a robust prompt besides "role".

## Why it matters

Models can't check a database, the time, or an exchange rate. With **tool calling** (also called *function calling*), the model asks *your code* to run a function and then uses the result. Every "agent" is this loop plus some decisions about which tools to offer. About half of AI-engineer job posts ask for agents and tool use ([research §4](../../../research/report.md#4-what-employers-ask-for)).

## Predict first

The model calls `convert_currency` once and then answers. How many times was the model called, and roughly how many *input* tokens did the second call use compared with the first? (More, less, same?)

## Concepts

### How a tool call works

The model never runs anything. It returns a **request** to call a function: a `FunctionCallContent` with a name, arguments and a call id. Your code runs it and sends back a `FunctionResultContent` with the same call id. Then the model is called **again**, with the whole history.

```mermaid
sequenceDiagram
  participant U as User
  participant G as Gateway (ToolLoop)
  participant M as Model
  participant T as Tool (C# method)
  U->>G: "100 USD in MXN?"
  G->>M: messages + tool definitions
  M-->>G: FunctionCall convert_currency(100, USD, MXN) id=1
  G->>T: ConvertCurrency(100, "USD", "MXN")
  T-->>G: "100 USD = 1850 MXN"
  G->>M: messages + call + FunctionResult id=1
  M-->>G: "100 USD is 1,850 MXN."
  G-->>U: answer (usage = sum of both calls)
```

That's why the second call's input is *bigger*: it includes the tool definitions, the call and the result. In the live run that built this course, one currency conversion took **775 input tokens**, compared with ~20 for a plain question. Tool loops multiply cost.

### Defining tools in .NET

`AIFunctionFactory.Create(method, name)` turns any C# method into an `AIFunction` with a JSON schema built from its parameters. The `[Description]` attributes are the documentation the model reads, so write them for a model: say what the tool does, when to use it, and the units and formats. See the worked example `capstone/src/AiGateway/Tools/BuiltInTools.cs`.

### The loop and its guard rails

`ChatClientBuilder.UseFunctionInvocation()` (MEAI's `FunctionInvokingChatClient`) runs this loop for you in production. You write it once by hand so you know what it does and where it can go wrong:

- **Bound it.** A confused model can call tools forever. Cap the number of model calls (`MaximumIterationsPerRequest` in the library).
- **Default-deny.** A client gets only the tools on its allowlist. More tools = more ways to misuse them (Module 10).
- **Report errors to the model**, not to the user, and never include stack traces: tool output goes back into the model's context and maybe into logs.
- **Unknown tool names happen.** Small models invent tools. Answer with an error message; don't crash.

### Workflow or agent?

Anthropic's *Building effective agents* distinguishes **workflows** (your code decides the steps: chaining, routing, evaluator-optimizer) from **agents** (the model decides the steps in a loop like this one). Start with a workflow, and use an agent only when the steps really can't be known in advance. Extension E1 builds a workflow with Microsoft Agent Framework.

## Lab

- **04.1** `Tools/ToolRegistry.cs` — `GetToolsFor(client)`. The starter returns *all* tools for everyone: the most common real-world mistake.
- **04.2** `Tools/ToolLoop.cs` — the loop. Read the spec carefully: copy the options, sum the usage, one tool message per round, bound the calls.

```bash
dotnet run tools/lab.cs -- check 04
```

<details><summary>Hint for 04.2</summary>Find calls with <code>response.Messages.SelectMany(m => m.Contents).OfType&lt;FunctionCallContent&gt;()</code>. Run a tool with <code>await tool.InvokeAsync(new AIFunctionArguments(call.Arguments), ct)</code>.</details>

### See it live

```bash
curl -s localhost:5080/v1/chat -H "Authorization: Bearer dev-key-change-me" -H "Content-Type: application/json" \
  -d '{"messages":[{"role":"user","content":"How much is 250 USD in MXN? Use the tool. /no_think"}],"useTools":true}'
```

Compare `usage.inputTokens` with a call without `useTools`.

## Agent drill 04

Ask your agent: *"Add a tool `get_exchange_rate_date` that returns the date of the demo rates."* Review: did it write a `[Description]` a model can use? Did it register the tool in `BuiltInTools.All()`? Did it think about the allowlist in `appsettings.Development.json`? Should it have one? Discard the change afterwards.

## Retrieval check and flashcards

- Answer the questions in [quiz.md](quiz.md) from memory before opening the answers (or use the quiz on the course website).
- Add this module's flashcards: in Anki, search `tag:m04` in the imported deck and unsuspend, or review them on the website.
- Next session, start with the warm-up questions of the next module: they revisit this one.

## Going further

- MEAI function calling: https://learn.microsoft.com/dotnet/ai/quickstarts/use-function-calling
- Anthropic, *Building effective agents*: https://www.anthropic.com/research/building-effective-agents
