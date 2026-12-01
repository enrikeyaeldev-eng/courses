[English](quiz.md) · **Español**

# Práctica de recuperación

Responde cada pregunta **de memoria, en voz alta o en papel**, antes de abrir la respuesta. Equivocarte primero y luego comprobar es lo que hace que se te quede.

**1. ¿Quién ejecuta una llamada a herramienta?**

- A) El modelo
- B) Tu código
- C) Los servidores del proveedor

<details><summary>Respuesta</summary>

B) Tu código — El modelo solo solicita la llamada.
</details>

**2. Un bucle con una sola llamada a herramienta hace ¿cuántas llamadas al modelo?**

- A) 1
- B) 2
- C) 3

<details><summary>Respuesta</summary>

B) 2 — Una para pedir la herramienta y otra para responder con el resultado.
</details>

**3. ¿Cuatro protecciones de un bucle de herramientas?**

<details><summary>Respuesta</summary>

Limitar las iteraciones, listas de permitidos con denegación por defecto, reportar errores al modelo sin stack traces y manejar nombres de herramientas desconocidos.
</details>

**4. Un usuario pregunta "¿Cuánto son 250 USD en MXN hoy?". ¿Mejor técnica?**

- A) Mejor prompt
- B) Salida estructurada
- C) Llamada a una herramienta de tipo de cambio
- D) RAG sobre documentos viejos

<details><summary>Respuesta</summary>

C) Llamada a una herramienta de tipo de cambio — El modelo no puede saber el tipo de cambio de hoy; necesita datos en vivo.
</details>

**5. Workflow vs agente: ¿con cuál empiezas?**

- A) Agente: es más flexible
- B) Workflow: predecible y testeable; usa un agente solo cuando los pasos no se pueden conocer de antemano

<details><summary>Respuesta</summary>

B) Workflow: predecible y testeable; usa un agente solo cuando los pasos no se pueden conocer de antemano — Recomendación de Anthropic.
</details>

[Volver al módulo](README.es.md)
