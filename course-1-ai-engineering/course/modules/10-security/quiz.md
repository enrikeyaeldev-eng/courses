**English** · [Español](quiz.es.md)

# Retrieval check

Answer each question **from memory, out loud or on paper**, before opening the answer. Getting it wrong first and then checking is what makes it stick.

**1. Direct vs indirect prompt injection?**

<details><summary>Answer</summary>

Direct: the user types the attack. Indirect: the attack hides in content the model reads (web pages, documents, tool/MCP results).
</details>

**2. The three legs of the lethal trifecta?**

<details><summary>Answer</summary>

Access to private data, exposure to untrusted content, ability to communicate externally. Remove one leg.
</details>

**3. Can a regex/classifier filter reliably stop prompt injection?**

- A) Yes
- B) No: defense must be architectural (least privilege, no trifecta, human approval, untrusted output)

<details><summary>Answer</summary>

B) No: defense must be architectural (least privilege, no trifecta, human approval, untrusted output)
</details>

**4. Why validate card numbers with Luhn before redacting?**

- A) Speed
- B) So order numbers and IDs that aren't cards are not redacted
- C) PCI requires it

<details><summary>Answer</summary>

B) So order numbers and IDs that aren't cards are not redacted
</details>

**5. What ranks #1 and #2 in the OWASP Top 10 for LLM Applications (2026 edition)?**

<details><summary>Answer</summary>

Prompt Injection, then Sensitive Information Disclosure.
</details>

**6. An assistant reads the user's inbox and can send HTTP requests. Safest fix?**

- A) Better system prompt
- B) Regex screen on emails
- C) Remove the ability to communicate externally (or require human approval)

<details><summary>Answer</summary>

C) Remove the ability to communicate externally (or require human approval) — Cut a leg of the trifecta.
</details>

[Back to the module](README.md)
