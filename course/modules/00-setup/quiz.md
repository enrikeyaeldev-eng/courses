**English** · [Español](quiz.es.md)

# Retrieval check

Answer each question **from memory, out loud or on paper**, before opening the answer. Getting it wrong first and then checking is what makes it stick.

**1. Which command checks that your setup (SDK, Ollama, models) works?**

<details><summary>Answer</summary>

dotnet run tools/lab.cs -- doctor
</details>

**2. How do you know a lab step is done?**

<details><summary>Answer</summary>

`dotnet run tools/lab.cs -- check NN.N` is green (all its tests pass).
</details>

**3. Why does the course ask you to write lab code yourself instead of letting a coding agent do it?**

- A) Agents can't write C#
- B) Generating the solution yourself is what builds the skill; agents are practised separately with review as the graded skill
- C) The tests detect agent-written code

<details><summary>Answer</summary>

B) Generating the solution yourself is what builds the skill; agents are practised separately with review as the graded skill — Retrieval and generation build durable skill; accepting code builds recognition only.
</details>

[Back to the module](README.md)
