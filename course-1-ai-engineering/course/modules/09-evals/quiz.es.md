[English](quiz.md) · **Español**

# Práctica de recuperación

Responde cada pregunta **de memoria, en voz alta o en papel**, antes de abrir la respuesta. Equivocarte primero y luego comprobar es lo que hace que se te quede.

**1. Según quienes trabajan con evals, ¿cuál es el primer paso para construirlas?**

<details><summary>Respuesta</summary>

Mirar salidas reales (análisis de errores): leer 20–50, describir las fallas en palabras simples y agruparlas; cada grupo se vuelve una verificación.
</details>

**2. ¿Qué verificación prefieres cuando puede expresar el requisito?**

- A) Juez LLM
- B) Verificación en código
- C) Revisión humana

<details><summary>Respuesta</summary>

B) Verificación en código — Gratis, instantánea y determinista.
</details>

**3. ¿Tres sesgos conocidos del LLM como juez (Zheng et al. 2023)?**

<details><summary>Respuesta</summary>

Sesgo de posición, sesgo de verbosidad y autopreferencia.
</details>

**4. La respuesta del juez no se puede interpretar. El caso debe…**

- A) pasar
- B) fallar (falla cerrada)
- C) omitirse

<details><summary>Respuesta</summary>

B) fallar (falla cerrada) — Una calificación ilegible nunca debe contar como aprobada.
</details>

**5. ¿Cómo reduces el sesgo de posición al comparar en pares?**

- A) Solo con un modelo más grande
- B) Preguntar dos veces con las respuestas invertidas; si no coinciden = empate
- C) Poner siempre primero la mejor respuesta

<details><summary>Respuesta</summary>

B) Preguntar dos veces con las respuestas invertidas; si no coinciden = empate
</details>

**6. La tasa de aprobación bajó de 85% a 70% tras actualizar el modelo. ¿Primer paso?**

- A) Revertir y no actualizar nunca
- B) Leer los casos que fallan para ver qué cambió y luego decidir
- C) Bajar el umbral

<details><summary>Respuesta</summary>

B) Leer los casos que fallan para ver qué cambió y luego decidir — Mira los datos antes de actuar.
</details>

[Volver al módulo](README.es.md)
