[English](quiz.md) · **Español**

# Práctica de recuperación

Responde cada pregunta **de memoria, en voz alta o en papel**, antes de abrir la respuesta. Equivocarte primero y luego comprobar es lo que hace que se te quede.

**1. ¿Qué es un embedding?**

<details><summary>Respuesta</summary>

Un vector que representa el significado de un texto; los significados parecidos apuntan en direcciones parecidas.
</details>

**2. ¿Fórmula de la similitud coseno?**

<details><summary>Respuesta</summary>

producto punto(a,b) / (|a| × |b|), de −1 a 1.
</details>

**3. ¿Por qué guardar la ruta de encabezados con cada chunk?**

- A) La base vectorial lo exige
- B) Da contexto al embedding y hace legibles las citas
- C) Para hacer los chunks más largos

<details><summary>Respuesta</summary>

B) Da contexto al embedding y hace legibles las citas
</details>

**4. La búsqueda no encuentra nada sobre el umbral. ¿Qué debe hacer el servicio RAG?**

- A) Preguntarle al modelo de todos modos
- B) Responder "no encontrado" sin llamar al modelo
- C) Bajar el umbral a cero

<details><summary>Respuesta</summary>

B) Responder "no encontrado" sin llamar al modelo — Ahorra dinero y elimina la oportunidad de alucinar.
</details>

**5. La respuesta cita [7] pero enviaste 4 fuentes. ¿Qué es?**

- A) Un error de redondeo
- B) Una cita alucinada que puedes detectar en código
- C) Está bien

<details><summary>Respuesta</summary>

B) Una cita alucinada que puedes detectar en código
</details>

**6. El bot debe responder con un manual interno de 200 páginas que cambia cada mes. ¿Mejor enfoque?**

- A) Fine-tuning de un modelo
- B) Meter todo el manual en cada prompt
- C) RAG con citas
- D) Una herramienta que devuelve la hora

<details><summary>Respuesta</summary>

C) RAG con citas — Más barato y actualizado; las citas hacen verificables las respuestas.
</details>

**7. ¿Dónde son más débiles los embeddings, lo que motiva la búsqueda híbrida (palabras clave + vectores)?**

- A) Párrafos largos
- B) Términos exactos como códigos de error, nombres de producto, IDs
- C) Texto en español

<details><summary>Respuesta</summary>

B) Términos exactos como códigos de error, nombres de producto, IDs
</details>

[Volver al módulo](README.es.md)
