[English](quiz.md) · **Español**

# Práctica de recuperación

Responde cada pregunta **de memoria, en voz alta o en papel**, antes de abrir la respuesta. Equivocarte primero y luego comprobar es lo que hace que se te quede.

**1. Regla práctica: ¿cuántos caracteres por token, aproximadamente, en inglés?**

<details><summary>Respuesta</summary>

Unos 4 (más tokens por carácter en español, código y emoji).
</details>

**2. Un chatbot "olvida" el inicio de una conversación larga. ¿Causa más probable?**

- A) Se reinició la memoria del modelo
- B) El historial ya no cabe en la ventana de contexto y se descartaron los turnos viejos
- C) La temperatura es muy alta

<details><summary>Respuesta</summary>

B) El historial ya no cabe en la ventana de contexto y se descartaron los turnos viejos — El modelo solo ve lo que se envía en la petición actual.
</details>

**3. Envías el mismo prompt 5 veces con temperatura 0. ¿Qué debes esperar?**

- A) Siempre la misma salida
- B) Normalmente parecida, pero no garantizado que sea idéntica
- C) Cinco respuestas distintas

<details><summary>Respuesta</summary>

B) Normalmente parecida, pero no garantizado que sea idéntica — El batching, el hardware y las actualizaciones silenciosas del modelo pueden cambiar la salida incluso con temperatura 0.
</details>

**4. Un modelo con "thinking" y maxTokens=30 devuelve respuesta vacía con finishReason "length". ¿Por qué?**

- A) El modelo falló
- B) Los tokens de razonamiento ocultos consumieron todo el presupuesto de salida
- C) El prompt era demasiado largo

<details><summary>Respuesta</summary>

B) Los tokens de razonamiento ocultos consumieron todo el presupuesto de salida — Los tokens de razonamiento cuentan como tokens de salida.
</details>

**5. ¿Fórmula del costo de una petición?**

<details><summary>Respuesta</summary>

(entrada − en caché) × precio de entrada + en caché × precio de caché + salida × precio de salida, por millón de tokens.
</details>

**6. ¿Qué suele costar más por token?**

- A) Tokens de entrada
- B) Tokens de salida
- C) Siempre cuestan lo mismo

<details><summary>Respuesta</summary>

B) Tokens de salida — Los tokens de salida suelen costar de 3 a 5 veces más que los de entrada.
</details>

[Volver al módulo](README.es.md)
