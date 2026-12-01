**English** · [Español](quiz.es.md)

# Retrieval check

Answer each question **from memory, out loud or on paper**, before opening the answer. Getting it wrong first and then checking is what makes it stick.

**1. Rule of thumb: about how many characters per token in English?**

<details><summary>Answer</summary>

About 4 (more tokens per character for Spanish, code and emoji).
</details>

**2. A chat bot 'forgets' the start of a long conversation. Most likely cause?**

- A) The model's memory was reset
- B) The history no longer fits in the context window and old turns were dropped
- C) Temperature is too high

<details><summary>Answer</summary>

B) The history no longer fits in the context window and old turns were dropped — Models only see what is sent in the current request.
</details>

**3. You send the same prompt 5 times at temperature 0. What should you expect?**

- A) Always identical output
- B) Usually similar, but not guaranteed identical
- C) Five different answers

<details><summary>Answer</summary>

B) Usually similar, but not guaranteed identical — Batching, hardware non-determinism and silent model updates can change outputs even at temperature 0.
</details>

**4. A response comes back empty with finishReason "length" from a thinking model with maxTokens=30. Why?**

- A) The model crashed
- B) The output budget was used up by hidden reasoning tokens
- C) The prompt was too long

<details><summary>Answer</summary>

B) The output budget was used up by hidden reasoning tokens — Thinking tokens count as output tokens.
</details>

**5. Cost formula for one request?**

<details><summary>Answer</summary>

(input − cached) × input price + cached × cached price + output × output price, per million tokens.
</details>

**6. Which usually costs more per token?**

- A) Input tokens
- B) Output tokens
- C) They always cost the same

<details><summary>Answer</summary>

B) Output tokens — Output tokens typically cost 3–5× input tokens.
</details>

[Back to the module](README.md)
