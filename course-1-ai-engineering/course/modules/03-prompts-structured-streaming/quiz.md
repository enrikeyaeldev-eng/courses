**English** · [Español](quiz.es.md)

# Retrieval check

Answer each question **from memory, out loud or on paper**, before opening the answer. Getting it wrong first and then checking is what makes it stick.

**1. A JSON schema in the request guarantees…**

- A) the values are correct
- B) the output has the right shape (when the provider enforces it), not that it is correct
- C) nothing at all

<details><summary>Answer</summary>

B) the output has the right shape (when the provider enforces it), not that it is correct — Shape, not truth: validate business rules in code.
</details>

**2. Three steps of robust structured extraction?**

<details><summary>Answer</summary>

Ask with a schema at temperature 0, validate business rules in code, repair once with the specific errors, then fail loudly.
</details>

**3. Two headers an SSE response needs?**

<details><summary>Answer</summary>

Content-Type: text/event-stream and Cache-Control: no-cache.
</details>

**4. Why must a prompt template not expand {{x}} inside values?**

- A) Performance
- B) A value containing {{secret}} could pull in other variables: an injection hole
- C) C# doesn't allow it

<details><summary>Answer</summary>

B) A value containing {{secret}} could pull in other variables: an injection hole — Values are data.
</details>

**5. The client disconnects mid-stream. What should the gateway do?**

- A) Keep generating and cache it
- B) Stop quietly; cancelling also stops the upstream model call so you stop paying
- C) Return 500

<details><summary>Answer</summary>

B) Stop quietly; cancelling also stops the upstream model call so you stop paying — The request's CancellationToken fires.
</details>

[Back to the module](README.md)
