# Diagnóstico: sáltate lo que ya sabes

[English](diagnostic.md) · **Español**

Responde cada pregunta **sin buscar nada** (unos 10 minutos en total). Después abre la respuesta. Si acertaste *y* estabas seguro, ese módulo es candidato a saltarse. Confírmalo haciendo que su lab salga en verde en menos de 30 minutos:

```bash
dotnet run tools/lab.cs -- check NN
```

Si lo logras, sáltate la lectura, haz el quiz del módulo y agrega sus tarjetas. Si no, toma el módulo.

| # | Pregunta | Módulo |
|---|---|---|
| 1 | Un modelo devuelve una respuesta vacía con `finishReason: "length"` y `maxTokens: 30`. Da dos causas posibles. | 01 |
| 2 | Escribe la firma del método de `IChatClient` para una llamada sin streaming y nombra el tipo que lleva la temperatura y las herramientas. | 02 |
| 3 | ¿Cómo obtienes un objeto de C# tipado de un modelo con Microsoft.Extensions.AI, y qué tienes que revisar tú todavía? | 03 |
| 4 | Dibuja la secuencia de mensajes de una llamada a herramienta (quién envía qué, cuántas llamadas al modelo). | 04 |
| 5 | ¿Qué cambió en la revisión 2026-07-28 de la especificación MCP, y qué comando de .NET genera un servidor MCP? | 05 |
| 6 | ¿Qué errores de un proveedor deben activar el fallback a otro proveedor, y cuáles no? | 06 |
| 7 | ¿Dónde debe ir el seguimiento de costos dentro de un pipeline de middleware de chat respecto a una caché de respuestas, y por qué? | 07 |
| 8 | Explica el solapamiento (overlap) de chunks y por qué validarías las citas en código. | 08 |
| 9 | Nombra tres sesgos del LLM como juez y una mitigación para cada uno. | 09 |
| 10 | ¿Qué es el "lethal trifecta" y cuál es la única solución fiable? | 10 |
| 11 | ¿Qué va en un `AGENTS.md`, y cómo comprobarías si tus pruebas de revisión son lo bastante buenas? | 11 |

<details><summary>Respuestas</summary>

1. Los tokens de razonamiento ("thinking") agotaron el presupuesto de salida, o la respuesta simplemente mide más de 30 tokens. (Módulo 01)
2. `Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken ct = default)`. `ChatOptions` lleva temperatura, herramientas, formato de respuesta, etc. (Módulo 02)
3. `client.GetResponseAsync<T>(…)` y luego `TryGetResult(out var t)`. Todavía tienes que validar las reglas de negocio (un schema garantiza la forma, no la verdad), y reparar o fallar. (Módulo 03)
4. Usuario → gateway → modelo (con definiciones de herramientas) → el modelo devuelve FunctionCall → el gateway ejecuta la herramienta → el gateway envía la llamada + FunctionResult → el modelo responde. Dos llamadas al modelo. (Módulo 04)
5. Se volvió sin estado (sin handshake inicial obligatorio, sin id de sesión); Roots, Sampling, Logging y HTTP+SSE quedan obsoletos. `dotnet new mcpserver` (con `--transport remote` para HTTP). (Módulo 05)
6. Fallback en errores transitorios: sin conexión, 408, 429, 5xx, timeouts. No en 400/401/404, errores de argumentos ni cuando el cliente cancela. (Módulo 06)
7. Dentro de la caché (más cerca del proveedor), para que los aciertos de caché no se cobren. (Módulo 07)
8. Ventanas vecinas comparten algunos caracteres, así un texto cortado en el límite aparece completo en algún chunk. Un número de cita fuera de las fuentes que enviaste es una alucinación que detectas gratis. (Módulo 08)
9. Sesgo de posición → invertir el orden y tratar el desacuerdo como empate. Sesgo de verbosidad → rúbricas binarias sobre contenido concreto, comparaciones con longitud controlada. Autopreferencia → juez de otra familia de modelos y comprobarlo contra etiquetas humanas. (Módulo 09)
10. Datos privados + contenido no confiable + capacidad de comunicarse hacia afuera en un mismo agente. Solución: quitar una pata (o exigir aprobación humana para acciones externas). (Módulo 10)
11. Comandos de build/test, convenciones y límites (+ una lista de revisión). Mutation testing: siembra defectos y verifica que tus pruebas fallen con cada uno. (Módulo 11)
</details>
