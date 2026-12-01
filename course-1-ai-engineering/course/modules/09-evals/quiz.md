**English** · [Español](quiz.es.md)

# Retrieval check

Answer each question **from memory, out loud or on paper**, before opening the answer. Getting it wrong first and then checking is what makes it stick.

**1. First step of building evals, according to practitioners?**

<details><summary>Answer</summary>

Look at real outputs (error analysis): read 20–50, describe failures in plain words, group them; each group becomes a check.
</details>

**2. Which check should you prefer when it can express the requirement?**

- A) LLM judge
- B) Code-based check
- C) Human review

<details><summary>Answer</summary>

B) Code-based check — Free, instant, deterministic.
</details>

**3. Three known LLM-judge biases (Zheng et al. 2023)?**

<details><summary>Answer</summary>

Position bias, verbosity bias, self-preference (self-enhancement).
</details>

**4. The judge's reply can't be parsed. The case should…**

- A) pass
- B) fail (fail closed)
- C) be skipped

<details><summary>Answer</summary>

B) fail (fail closed) — An unparseable grade must never count as a pass.
</details>

**5. How do you reduce position bias in pairwise judging?**

- A) Use a bigger model only
- B) Ask twice with the answers swapped; disagreement = tie
- C) Always put the best answer first

<details><summary>Answer</summary>

B) Ask twice with the answers swapped; disagreement = tie
</details>

**6. Pass rate dropped from 85% to 70% after a model upgrade. First move?**

- A) Roll back immediately and never upgrade
- B) Read the failing cases to see what changed, then decide
- C) Lower the threshold

<details><summary>Answer</summary>

B) Read the failing cases to see what changed, then decide — Look at the data before acting.
</details>

[Back to the module](README.md)
