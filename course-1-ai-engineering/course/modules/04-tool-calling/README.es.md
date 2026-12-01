# Módulo 04 — Llamadas a herramientas y el bucle de agente

[English](README.md) · **Español**

**Tiempo:** ~4 h (dos sesiones) · **Pasos:** 04.1 lista de herramientas permitidas (≈45 min) · 04.2 el bucle a mano (≈2.5 h)

## Calentamiento

1. ¿Qué garantiza un JSON schema y qué no? 2. ¿Por qué un endpoint SSE debe hacer flush después de cada evento? 3. Nombra dos partes de un prompt robusto además del "rol".

## Por qué importa

Los modelos no pueden consultar una base de datos, la hora o un tipo de cambio. Con las **llamadas a herramientas** (*tool calling* o *function calling*), el modelo le pide a *tu código* que ejecute una función y luego usa el resultado. Todo "agente" es este bucle más algunas decisiones sobre qué herramientas ofrecer. Cerca de la mitad de las ofertas de AI engineer piden agentes y uso de herramientas ([investigación §4](../../../research/report.md#4-what-employers-ask-for)).

## Predice primero

El modelo llama a `convert_currency` una vez y luego responde. ¿Cuántas veces se llamó al modelo y, más o menos, cuántos tokens de *entrada* usó la segunda llamada comparada con la primera? (¿Más, menos, igual?)

## Conceptos

### Cómo funciona una llamada a herramienta

El modelo nunca ejecuta nada. Devuelve una **solicitud** de llamar a una función: un `FunctionCallContent` con nombre, argumentos y un id de llamada. Tu código la ejecuta y devuelve un `FunctionResultContent` con el mismo id. Luego se llama **otra vez** al modelo con todo el historial.

```mermaid
sequenceDiagram
  participant U as Usuario
  participant G as Gateway (ToolLoop)
  participant M as Modelo
  participant T as Herramienta (método C#)
  U->>G: "¿100 USD en MXN?"
  G->>M: mensajes + definiciones de herramientas
  M-->>G: FunctionCall convert_currency(100, USD, MXN) id=1
  G->>T: ConvertCurrency(100, "USD", "MXN")
  T-->>G: "100 USD = 1850 MXN"
  G->>M: mensajes + llamada + FunctionResult id=1
  M-->>G: "100 USD son 1,850 MXN."
  G-->>U: respuesta (uso = suma de ambas llamadas)
```

Por eso la entrada de la segunda llamada es *mayor*: incluye las definiciones de herramientas, la llamada y el resultado. En la corrida en vivo con la que se construyó este curso, una conversión de moneda costó **775 tokens de entrada**, contra ~20 de una pregunta simple. Los bucles de herramientas multiplican el costo.

### Definir herramientas en .NET

`AIFunctionFactory.Create(method, name)` convierte cualquier método de C# en un `AIFunction` con un JSON schema generado a partir de sus parámetros. Los atributos `[Description]` son la documentación que lee el modelo: escríbelos para un modelo. Di qué hace la herramienta, cuándo usarla, y en qué unidades y formatos. Ver el ejemplo resuelto `capstone/src/AiGateway/Tools/BuiltInTools.cs`.

### El bucle y sus protecciones

`ChatClientBuilder.UseFunctionInvocation()` (el `FunctionInvokingChatClient` de MEAI) ejecuta este bucle por ti en producción. Lo escribes una vez a mano para saber qué hace y dónde puede fallar:

- **Ponle límite.** Un modelo confundido puede llamar herramientas para siempre. Limita el número de llamadas al modelo (`MaximumIterationsPerRequest` en la librería).
- **Denegar por defecto.** Un cliente solo recibe las herramientas de su lista de permitidas. Más herramientas = más formas de abusar de ellas (Módulo 10).
- **Reporta los errores al modelo**, no al usuario, y nunca incluyas stack traces: la salida de las herramientas vuelve al contexto del modelo y quizá a los logs.
- **Los nombres desconocidos pasan.** Los modelos pequeños inventan herramientas. Responde con un mensaje de error; no truenes.

### ¿Workflow o agente?

El artículo *Building effective agents* de Anthropic distingue los **workflows** (tu código decide los pasos: encadenar, rutear, evaluador-optimizador) de los **agentes** (el modelo decide los pasos en un bucle como este). Empieza con un workflow, y usa un agente solo cuando los pasos realmente no se pueden conocer de antemano. La Extensión E1 construye un workflow con Microsoft Agent Framework.

## Lab

- **04.1** `Tools/ToolRegistry.cs`: `GetToolsFor(client)`. El starter devuelve *todas* las herramientas a todos los clientes: el error más común en la vida real.
- **04.2** `Tools/ToolLoop.cs`: el bucle. Lee la especificación con cuidado: copia las opciones, suma el uso, un mensaje de herramienta por ronda, limita las llamadas.

```bash
dotnet run tools/lab.cs -- check 04
```

<details><summary>Pista para 04.2</summary>Encuentra las llamadas con <code>response.Messages.SelectMany(m => m.Contents).OfType&lt;FunctionCallContent&gt;()</code>. Ejecuta una herramienta con <code>await tool.InvokeAsync(new AIFunctionArguments(call.Arguments), ct)</code>.</details>

### Míralo en vivo

```bash
curl -s localhost:5080/v1/chat -H "Authorization: Bearer dev-key-change-me" -H "Content-Type: application/json" \
  -d '{"messages":[{"role":"user","content":"How much is 250 USD in MXN? Use the tool. /no_think"}],"useTools":true}'
```

Compara `usage.inputTokens` con una llamada sin `useTools`.

## Ejercicio con agente 04

Pídele a tu agente: *"Agrega una herramienta `get_exchange_rate_date` que devuelva la fecha de las tasas de demostración."* Revisa: ¿escribió un `[Description]` que un modelo pueda usar? ¿Registró la herramienta en `BuiltInTools.All()`? ¿Pensó en la lista de permitidas de `appsettings.Development.json`? ¿Debería estar ahí? Al final descarta el cambio.

## Práctica de recuperación y tarjetas

- Responde las preguntas de [quiz.es.md](quiz.es.md) de memoria antes de abrir las respuestas (o usa el quiz del sitio web).
- Agrega las tarjetas de este módulo: en Anki, busca `tag:m04` y reactívalas, o repásalas en el sitio web.

## Para profundizar

- Function calling en MEAI: https://learn.microsoft.com/dotnet/ai/quickstarts/use-function-calling
- Anthropic, *Building effective agents*: https://www.anthropic.com/research/building-effective-agents
