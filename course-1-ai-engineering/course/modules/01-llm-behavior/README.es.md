# Módulo 01 — Cómo se comportan los LLMs en la práctica

[English](README.md) · **Español**

**Tiempo:** ~3 h (dos sesiones) · **Pasos:** 01.1 presupuesto de contexto (≈1 h) · 01.2 calculadora de costos (≈45 min) · experimento (≈45 min)

## Calentamiento (del Módulo 00)

1. ¿Qué comando corre las pruebas de un solo paso de lab? 2. ¿Qué marcan los `// TODO LAB`? *(Respuestas: práctica de recuperación del Módulo 00.)*

## Por qué importa

Todo problema en producción con LLMs (modelos de lenguaje grandes) empieza con uno de cuatro hechos: los modelos leen y escriben **tokens**, solo ven lo que cabe en la **ventana de contexto**, la misma entrada puede dar **salidas distintas**, y cada token cuesta **tiempo y dinero**. Quien razona en estos términos puede depurar una factura, un timeout o un bug de "el bot olvidó lo que le dije". Quien no, adivina.

## Predice primero

Antes de seguir leyendo, escribe tus respuestas:

1. `qwen3:1.7b` respondiendo "Say hi in 3 words": ¿cuántos tokens de salida?
2. Envías el mismo prompt 5 veces con temperatura 0. ¿Cuántas respuestas distintas?
3. Un chat tiene 40 mensajes. ¿Cuáles "recuerda" el modelo?

## Conceptos

### Tokens

Un **token** es la unidad que un modelo lee y escribe: una palabra común, parte de una palabra, un signo de puntuación. Un tokenizador convierte texto en ids de tokens. Regla práctica: **~4 caracteres por token en inglés**. El español, el código y los emoji usan más tokens por carácter. Los proveedores cobran por token, y los límites se miden en tokens.

### Ventana de contexto

La **ventana de contexto** es el máximo de tokens (entrada + salida) que un modelo puede manejar en una petición. Todo lo que el modelo "sabe" de tu conversación tiene que caber ahí: el system prompt, el historial, los documentos recuperados, los resultados de herramientas y espacio para la respuesta. Las apps de chat parecen recordar porque *el cliente reenvía todo el historial cada vez*. Cuando ya no cabe, hay que descartar algo: eso es el paso 01.1.

```mermaid
flowchart LR
  S[System prompt<br/>siempre se conserva] --> W
  H[Turnos viejos<br/>se descartan primero] --> W
  R[Turnos recientes<br/>se conservan mientras quepan] --> W
  U[Mensaje actual del usuario<br/>siempre se conserva] --> W
  W[Ventana de contexto<br/>entrada + espacio para la salida]
```

### No determinismo

Los modelos producen una distribución de probabilidad sobre el siguiente token y luego **muestrean** de ella. La **temperatura** escala esa distribución: 0 ≈ siempre elegir el token más probable (más repetible); más alta = más variedad. Incluso con temperatura 0 las salidas pueden variar entre corridas: batching en el servidor, diferencias de punto flotante en GPUs y actualizaciones silenciosas del modelo por parte del proveedor. Consecuencias:

- Nunca escribas una prueba que espere un texto exacto del modelo. Prueba *propiedades* (JSON válido, contiene X, cita una fuente): eso hacen las evals (Módulo 09).
- Solo guarda en caché las peticiones deterministas (Módulo 06).

### Tokens de razonamiento ("thinking")

Algunos modelos (qwen3 y muchos modelos de "razonamiento" en la nube) **piensan** antes de responder: generan primero tokens de razonamiento ocultos. Esto ayuda en problemas difíciles. En problemas fáciles multiplica los tokens de salida, la latencia y el costo. En el spike de este curso, `qwen3:0.6b` gastó **413 tokens de salida** para decir "Hi". Con `maxTokens: 30`, el gateway devolvió una **respuesta vacía con `finishReason: "length"`**: todo el presupuesto se fue en pensar. MEAI tiene un solo ajuste, independiente del proveedor, para esto: `ChatOptions.Reasoning = new() { Effort = ReasoningEffort.None }` apaga el razonamiento (`Low`/`Medium`/`High` piden más). En la verificación de este curso, qwen3:1.7b respondió "Name one Mexican state." con ~190 tokens de salida pensando y **10** sin pensar. Guías más viejas dicen que escribas `/no_think` en el prompt; el Ollama actual lo ignora y controla el razonamiento con un parámetro de la petición, así que usa la opción. El gateway apaga el razonamiento por defecto para modelos de Ollama (`Thinking` en la configuración del proveedor, ver CAPSTONE.md).

### Costo y latencia

- **Costo** = tokens de entrada × precio de entrada + tokens de salida × precio de salida. Los de salida suelen costar 3–5× más. Muchos proveedores descuentan la **entrada en caché**: un prefijo de prompt repetido que ya procesaron.
- **Latencia** = tiempo al primer token (crece con el largo de la entrada y la carga del servidor) + tokens de salida × tiempo por token. Domina la longitud de la salida. Así que pide respuestas cortas, apaga el razonamiento si no lo necesitas, y usa streaming (Módulo 03) para que el usuario vea avance.

### Elegir un modelo

Empieza con el **modelo más pequeño que pase tus evals**. Luego compara candidatos con tres números: tasa de aprobación, latencia p95 y costo por cada 1,000 peticiones. Más grande no es automáticamente mejor: es más lento, más caro y a veces peor siguiendo un formato estricto.

## Ejemplo resuelto

Abre `capstone/src/AiGateway/Llm/TokenCounting.cs`. `ApproximateTokenCounter` es la regla de los 4 caracteres. Sirve para *presupuestar* (decidir qué descartar), no para facturar. La facturación usa el `Usage` que reporta el proveedor.

## Lab

### Paso 01.1 — `ContextBudget.Fit` (≈ 1 h)

Archivo: `capstone/src/AiGateway/Llm/ContextBudget.cs`. Lee el comentario de documentación: es la especificación. Luego:

```bash
dotnet run tools/lab.cs -- check 01.1
```

<details><summary>Pista 1</summary>Primero marca qué mensajes son obligatorios (system + el último), suma su costo y lanza la excepción si eso solo ya excede el presupuesto.</details>
<details><summary>Pista 2</summary>Recorre hacia atrás desde el penúltimo mensaje. Detente en el primer mensaje que no quepa, para que el historial conservado no tenga huecos.</details>

### Paso 01.2 — `CostCalculator.Calculate` (≈ 45 min)

Archivo: `capstone/src/AiGateway/Llm/CostCalculator.cs`. Fíjate en un detalle: los tokens en caché son un *subconjunto* de los de entrada. Usa `decimal` para dinero, nunca `double`.

```bash
dotnet run tools/lab.cs -- check 01.2
```

### Experimento (≈ 45 min, en vivo, no se califica)

Crea `experiment.cs` y córrelo con `dotnet run experiment.cs` (el código es el mismo que en la [versión en inglés](README.md#experiment--45-min-live-not-graded)):

```csharp
#:package OllamaSharp@5.5.2
#:property PublishAot=false
using System.Diagnostics;
using Microsoft.Extensions.AI;
using OllamaSharp;

IChatClient chat = new OllamaApiClient(new Uri("http://localhost:11434"), "qwen3:1.7b");
// Reasoning = null lets qwen3 think (its default); Effort = None turns thinking off.
// (Writing "/no_think" in the prompt no longer works: current Ollama controls thinking with a request flag.)
foreach (var (label, reasoning, temp) in new (string, ReasoningOptions?, float)[] {
    ("think, t=0",    null, 0f),
    ("no_think, t=0", new() { Effort = ReasoningEffort.None }, 0f),
    ("no_think, t=1", new() { Effort = ReasoningEffort.None }, 1f) })
{
    var answers = new HashSet<string>();
    long outTokens = 0; var sw = Stopwatch.StartNew();
    for (var i = 0; i < 5; i++)
    {
        var r = await chat.GetResponseAsync("Name one Mexican state.", new ChatOptions { Temperature = temp, Reasoning = reasoning });
        answers.Add(r.Text.Trim()); outTokens += r.Usage?.OutputTokenCount ?? 0;
    }
    Console.WriteLine($"{label,-14} distinct answers: {answers.Count}  avg output tokens: {outTokens / 5}  avg ms: {sw.ElapsedMilliseconds / 5}");
}
```

Compara con tus predicciones. Escribe en tus notas una oración sobre lo que te sorprendió (escribirlo ayuda a recordarlo).

## Ejercicio con agente 01

Pídele a tu agente: *"Estima cuántos tokens tiene `capstone/data/handbook/api-usage-policy.md` y explica tu método."* Luego compruébalo con `ApproximateTokenCounter` (caracteres ÷ 4). ¿El agente mostró su método o solo dio un número? Pídele que explique la diferencia.

## Práctica de recuperación y tarjetas

- Responde las preguntas de [quiz.es.md](quiz.es.md) de memoria antes de abrir las respuestas (o usa el quiz del sitio web).
- Agrega las tarjetas de este módulo: en Anki, busca `tag:m01` en el mazo importado y reactívalas, o repásalas en el sitio web.
- En la próxima sesión, empieza con el calentamiento del siguiente módulo: vuelve sobre este.

## Para profundizar

- Microsoft Learn: *Understand tokens* — https://learn.microsoft.com/dotnet/ai/conceptual/understanding-tokens
- `Microsoft.ML.Tokenizers` para conteos exactos en modelos de la familia OpenAI.
