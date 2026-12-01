[English](quiz.md) · **Español**

# Práctica de recuperación

Responde cada pregunta **de memoria, en voz alta o en papel**, antes de abrir la respuesta. Equivocarte primero y luego comprobar es lo que hace que se te quede.

**1. ¿Qué comando verifica que tu entorno (SDK, Ollama, modelos) funciona?**

<details><summary>Respuesta</summary>

dotnet run tools/lab.cs -- doctor
</details>

**2. ¿Cómo sabes que terminaste un paso de laboratorio?**

<details><summary>Respuesta</summary>

`dotnet run tools/lab.cs -- check NN.N` sale en verde (pasan todas sus pruebas).
</details>

**3. ¿Por qué el curso te pide escribir tú el código de los labs en lugar de dejar que lo haga un agente?**

- A) Los agentes no saben escribir C#
- B) Generar la solución tú mismo es lo que construye la habilidad; con los agentes practicas aparte, y lo que se evalúa es la revisión
- C) Las pruebas detectan código escrito por agentes

<details><summary>Respuesta</summary>

B) Generar la solución tú mismo es lo que construye la habilidad; con los agentes practicas aparte, y lo que se evalúa es la revisión — Recuperar y generar construye habilidad duradera; aceptar código solo construye reconocimiento.
</details>

[Volver al módulo](README.es.md)
