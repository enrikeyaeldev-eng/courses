**English** · [Español](quiz.es.md)

# Retrieval check

Answer each question **from memory, out loud or on paper**, before opening the answer. Getting it wrong first and then checking is what makes it stick.

**1. What is an embedding?**

<details><summary>Answer</summary>

A vector representing a text's meaning; similar meanings point in similar directions.
</details>

**2. Cosine similarity formula?**

<details><summary>Answer</summary>

dot(a,b) / (|a| × |b|), from −1 to 1.
</details>

**3. Why keep the heading path with each chunk?**

- A) It's required by the vector DB
- B) It adds context to the embedding and makes citations readable
- C) To make chunks longer

<details><summary>Answer</summary>

B) It adds context to the embedding and makes citations readable
</details>

**4. Retrieval finds nothing above the threshold. What should the RAG service do?**

- A) Ask the model anyway
- B) Return 'not found' without calling the model
- C) Lower the threshold to zero

<details><summary>Answer</summary>

B) Return 'not found' without calling the model — Saves money and removes the chance to hallucinate.
</details>

**5. The answer cites [7] but you sent 4 sources. What is it?**

- A) A rounding error
- B) A hallucinated citation you can detect in code
- C) Fine

<details><summary>Answer</summary>

B) A hallucinated citation you can detect in code
</details>

**6. The bot must answer from a 200-page internal handbook that changes monthly. Best approach?**

- A) Fine-tune a model
- B) Put the whole handbook in every prompt
- C) RAG with citations
- D) A tool that returns the current time

<details><summary>Answer</summary>

C) RAG with citations — Cheaper and current; citations make answers checkable.
</details>

**7. Where are embeddings weakest, motivating hybrid (keyword + vector) search?**

- A) Long paragraphs
- B) Exact terms like error codes, product names, IDs
- C) Spanish text

<details><summary>Answer</summary>

B) Exact terms like error codes, product names, IDs
</details>

[Back to the module](README.md)
