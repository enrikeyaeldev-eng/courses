# Diagnostic — skip what you already know

**English** · [Español](diagnostic.es.md)

Answer each question **without looking anything up** (about 10 minutes in total). Then open the answer. If you were right *and* confident, that module is a skip candidate. Confirm it by making its lab green in under 30 minutes:

```bash
dotnet run tools/lab.cs -- check NN
```

If you can, skip the reading, do the module's quiz, and add its flashcards. If not, take the module.

| # | Question | Module |
|---|---|---|
| 1 | A model returns an empty answer with `finishReason: "length"` and `maxTokens: 30`. Give two possible causes. | 01 |
| 2 | Write the `IChatClient` method signature for a non-streaming call, and name the type that carries temperature and tools. | 02 |
| 3 | How do you get a typed C# object from a model with Microsoft.Extensions.AI, and what must you still check yourself? | 03 |
| 4 | Draw the message sequence of one tool call (who sends what, how many model calls). | 04 |
| 5 | What changed in the MCP spec revision 2026-07-28, and which .NET command scaffolds an MCP server? | 05 |
| 6 | Which provider errors should trigger fallback to another provider, and which should not? | 06 |
| 7 | Where in a chat middleware pipeline should cost tracking sit relative to a response cache, and why? | 07 |
| 8 | Explain chunk overlap and why you'd validate citations in code. | 08 |
| 9 | Name three biases of LLM-as-judge and one mitigation for each. | 09 |
| 10 | What is the "lethal trifecta", and what's the only reliable fix? | 10 |
| 11 | What goes in an `AGENTS.md`, and how would you test whether your review tests are good enough? | 11 |

<details><summary>Answers</summary>

1. Thinking/reasoning tokens used up the output budget, or the answer is simply longer than 30 tokens. (Module 01)
2. `Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken ct = default)`. `ChatOptions` carries temperature, tools, response format and so on. (Module 02)
3. `client.GetResponseAsync<T>(…)` then `TryGetResult(out var t)`. You must still validate business rules (a schema guarantees shape, not truth), and repair or fail. (Module 03)
4. User → gateway → model (with tool definitions) → model returns FunctionCall → gateway runs the tool → gateway sends call + FunctionResult → model answers. Two model calls. (Module 04)
5. It became stateless (no required initialize handshake, no session id); Roots, Sampling, Logging and HTTP+SSE are deprecated. `dotnet new mcpserver` (with `--transport remote` for HTTP). (Module 05)
6. Fallback on transient errors: no connection, 408, 429, 5xx, timeouts. Not on 400/401/404, argument errors or the caller cancelling. (Module 06)
7. Inside (closer to the provider than) the cache, so cache hits are not billed. (Module 07)
8. Neighbouring windows share a few characters, so text cut at a boundary still appears whole in one chunk. A citation number outside the sources you sent is a hallucination you can detect for free. (Module 08)
9. Position bias → swap the order and treat disagreement as a tie. Verbosity bias → binary rubrics about specific content, and length-controlled comparisons. Self-preference → use a judge from another model family, and check it against human labels. (Module 09)
10. Private data + untrusted content + ability to communicate externally in one agent. Fix: remove one leg (or require human approval for external actions). (Module 10)
11. Build/test commands, conventions and boundaries (+ a review checklist). Mutation testing: plant defects and check that your tests fail on each one. (Module 11)
</details>
