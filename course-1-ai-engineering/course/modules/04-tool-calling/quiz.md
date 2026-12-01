**English** · [Español](quiz.es.md)

# Retrieval check

Answer each question **from memory, out loud or on paper**, before opening the answer. Getting it wrong first and then checking is what makes it stick.

**1. Who executes a tool call?**

- A) The model
- B) Your code
- C) The provider's servers

<details><summary>Answer</summary>

B) Your code — The model only requests calls.
</details>

**2. A tool loop with one tool call makes how many model calls?**

- A) 1
- B) 2
- C) 3

<details><summary>Answer</summary>

B) 2 — One to request the tool, one to answer with the result.
</details>

**3. Four guard rails for a tool loop?**

<details><summary>Answer</summary>

Bound the iterations, default-deny allowlists, report tool errors to the model without stack traces, handle unknown tool names.
</details>

**4. A user asks 'What is 250 USD in MXN today?'. Best technique?**

- A) Better prompt
- B) Structured output
- C) Tool call to an exchange-rate function
- D) RAG over old docs

<details><summary>Answer</summary>

C) Tool call to an exchange-rate function — The model can't know today's rate; it needs live data.
</details>

**5. Workflow vs agent: which should you start with?**

- A) Agent: it's more flexible
- B) Workflow: predictable, testable; use an agent only when steps can't be known in advance

<details><summary>Answer</summary>

B) Workflow: predictable, testable; use an agent only when steps can't be known in advance — Anthropic's guidance.
</details>

[Back to the module](README.md)
