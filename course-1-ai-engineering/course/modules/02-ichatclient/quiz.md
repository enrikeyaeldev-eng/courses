**English** · [Español](quiz.es.md)

# Retrieval check

Answer each question **from memory, out loud or on paper**, before opening the answer. Getting it wrong first and then checking is what makes it stick.

**1. Name the two core Microsoft.Extensions.AI interfaces used in this course.**

<details><summary>Answer</summary>

IChatClient and IEmbeddingGenerator<string, Embedding<float>>.
</details>

**2. Which package should you use for Ollama with MEAI in late 2026?**

- A) Microsoft.Extensions.AI.Ollama
- B) OllamaSharp
- C) Semantic Kernel

<details><summary>Answer</summary>

B) OllamaSharp — Microsoft.Extensions.AI.Ollama is deprecated and points to OllamaSharp.
</details>

**3. In ChatClientBuilder(inner).UseA().UseB().Build(), which wrapper sees the request first?**

- A) A
- B) B
- C) inner

<details><summary>Answer</summary>

A) A — The first Use is outermost.
</details>

**4. How do you set Gateway:Providers:local:Model with an environment variable?**

<details><summary>Answer</summary>

Gateway__Providers__local__Model=… (double underscore replaces ':').
</details>

**5. Why is the Prices setting a list instead of a dictionary keyed by model id?**

- A) Lists are faster
- B) Model ids like qwen3:1.7b contain ':', the configuration path separator
- C) JSON doesn't support dictionaries

<details><summary>Answer</summary>

B) Model ids like qwen3:1.7b contain ':', the configuration path separator — The key would be split into nested sections.
</details>

**6. Why does the gateway reject client messages with role 'tool'?**

- A) Tools are disabled
- B) Clients could forge tool results and inject instructions
- C) The model doesn't understand that role

<details><summary>Answer</summary>

B) Clients could forge tool results and inject instructions — Tool results must come from the gateway itself.
</details>

[Back to the module](README.md)
