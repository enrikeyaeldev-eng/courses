[English](quiz.md) · **Español**

# Práctica de recuperación

Responde cada pregunta **de memoria, en voz alta o en papel**, antes de abrir la respuesta. Equivocarte primero y luego comprobar es lo que hace que se te quede.

**1. ¿Qué estandariza MCP?**

<details><summary>Respuesta</summary>

Cómo los clientes de IA descubren y llaman herramientas (y leen recursos y prompts) de servidores, con JSON-RPC sobre stdio o Streamable HTTP.
</details>

**2. ¿Qué cambió en la revisión 2026-07-28 de la especificación MCP?**

- A) Agregó WebSockets
- B) Se volvió sin estado: sin handshake obligatorio ni id de sesión
- C) Eliminó las herramientas

<details><summary>Respuesta</summary>

B) Se volvió sin estado: sin handshake obligatorio ni id de sesión — También quedaron obsoletos Roots, Sampling, Logging y HTTP+SSE.
</details>

**3. ¿Comando para generar un servidor MCP HTTP con el SDK de .NET 10?**

<details><summary>Respuesta</summary>

dotnet new mcpserver -n Nombre --transport remote
</details>

**4. ¿Por qué McpToolSource marca las herramientas de terceros como ReadsUntrustedContent?**

- A) Son lentas
- B) No controlas lo que devuelve otro servidor, así que es entrada no confiable para tu modelo
- C) MCP lo exige

<details><summary>Respuesta</summary>

B) No controlas lo que devuelve otro servidor, así que es entrada no confiable para tu modelo — Alimenta la verificación del trifecta.
</details>

**5. get_my_usage devuelve el uso de todos los clientes. ¿Qué tipo de bug es?**

- A) De rendimiento
- B) Fuga de datos entre clientes (falta de aislamiento)
- C) Cosmético

<details><summary>Respuesta</summary>

B) Fuga de datos entre clientes (falta de aislamiento) — Siempre limita los datos al cliente que llama.
</details>

[Volver al módulo](README.es.md)
