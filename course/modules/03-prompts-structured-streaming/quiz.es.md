[English](quiz.md) · **Español**

# Práctica de recuperación

Responde cada pregunta **de memoria, en voz alta o en papel**, antes de abrir la respuesta. Equivocarte primero y luego comprobar es lo que hace que se te quede.

**1. Un JSON schema en la petición garantiza…**

- A) que los valores son correctos
- B) que la salida tiene la forma correcta (si el proveedor lo aplica), no que sea correcta
- C) nada en absoluto

<details><summary>Respuesta</summary>

B) que la salida tiene la forma correcta (si el proveedor lo aplica), no que sea correcta — Forma, no verdad: valida las reglas de negocio en código.
</details>

**2. ¿Tres pasos de una extracción estructurada robusta?**

<details><summary>Respuesta</summary>

Pedir con schema y temperatura 0, validar reglas de negocio en código, reparar una vez con los errores concretos y luego fallar de forma visible.
</details>

**3. ¿Qué dos cabeceras necesita una respuesta SSE?**

<details><summary>Respuesta</summary>

Content-Type: text/event-stream y Cache-Control: no-cache.
</details>

**4. ¿Por qué una plantilla de prompt no debe expandir {{x}} dentro de los valores?**

- A) Rendimiento
- B) Un valor con {{secret}} podría traer otras variables: un hueco de inyección
- C) C# no lo permite

<details><summary>Respuesta</summary>

B) Un valor con {{secret}} podría traer otras variables: un hueco de inyección — Los valores son datos.
</details>

**5. El cliente se desconecta a mitad del streaming. ¿Qué debe hacer el gateway?**

- A) Seguir generando y guardarlo en caché
- B) Parar sin errores; al cancelar también se corta la llamada al modelo y dejas de pagar
- C) Devolver 500

<details><summary>Respuesta</summary>

B) Parar sin errores; al cancelar también se corta la llamada al modelo y dejas de pagar — Se dispara el CancellationToken de la petición.
</details>

[Volver al módulo](README.es.md)
