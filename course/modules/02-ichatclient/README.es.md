# Módulo 02 — Llamar modelos detrás de `IChatClient`

[English](README.md) · **Español**

**Tiempo:** ~5 h (dos o tres sesiones) · **Pasos:** 02.1 fábrica de proveedores (≈1.5 h) · 02.2 router de modelos (≈1 h) · 02.3 mapeo del endpoint de chat (≈1.5 h)

## Calentamiento

1. ¿Por qué una app de chat reenvía toda la conversación en cada petición? 2. ¿Qué cuesta más por token, la entrada o la salida? 3. ¿Qué te dice `finishReason: "length"`?

## Por qué importa

Los proveedores, modelos y precios cambian cada pocos meses. Si tienes llamadas a `OpenAIClient` o `AmazonBedrockRuntimeClient` regadas por todo tu código, cada cambio es una reescritura. Una **abstracción independiente del proveedor** encierra al proveedor en una sola fábrica. Eso es justo lo que un AI gateway le ofrece al resto de la empresa.

## Predice primero

Tu empresa cambia del proveedor A al proveedor B. Con el diseño de este módulo, ¿cuántos archivos cambian? (Respuesta al final.)

## Conceptos

### `Microsoft.Extensions.AI` (MEAI)

Las abstracciones estándar de Microsoft para IA en .NET (GA; versión 11.0.1 al 2026-12-01). Las dos interfaces que más vas a usar:

```csharp
public interface IChatClient : IDisposable
{
    Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken ct = default);
    IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken ct = default);
    object? GetService(Type serviceType, object? serviceKey = null);
}
// e IEmbeddingGenerator<string, Embedding<float>> para embeddings (Módulo 08)
```

- `ChatMessage` = un rol (`System`, `User`, `Assistant`, `Tool`) + una lista de `AIContent` (texto, imágenes, llamadas a funciones, resultados, uso…).
- `ChatOptions` = temperatura, máximo de tokens de salida, herramientas, formato de respuesta, id de modelo, y `AdditionalProperties` para todo lo demás.
- `ChatResponse` = mensajes + `Usage` (conteo de tokens) + `FinishReason` + `ModelId`.
- `GetService<ChatClientMetadata>()` te dice el nombre del proveedor, el endpoint y el modelo por defecto.

Implementaciones: **OllamaSharp** (`OllamaApiClient` implementa `IChatClient`; el paquete viejo `Microsoft.Extensions.AI.Ollama` está obsoleto), **Microsoft.Extensions.AI.OpenAI** (`.AsIChatClient()` sobre el `ChatClient` del SDK de OpenAI; funciona con cualquier endpoint compatible con OpenAI), **AWS.Bedrock.MEAI** (`.AsIChatClient(modelId)` sobre `AmazonBedrockRuntimeClient`), y Azure, Anthropic y otros.

### Middleware: la idea del pipeline

Como todo es un `IChatClient`, puedes envolver un cliente en otro, igual que el middleware de ASP.NET Core:

```csharp
IChatClient client = new ChatClientBuilder(providerClient)
    .UseOpenTelemetry()          // el más externo
    .UseDistributedCache(cache)
    .UseFunctionInvocation()
    .Build();                    // providerClient es el más interno
```

Todo el valor del gateway (caché, fallback, seguimiento de costos, ocultar datos personales) se construye así. Lee el ejemplo resuelto: `capstone/src/AiGateway/Providers/GatewayChatClients.cs`.

```mermaid
flowchart LR
  A[POST /v1/chat] --> B[ChatMapping<br/>DTO → ChatMessage]
  B --> C[GatewayChatClients.GetClient alias]
  C --> D[ModelRouter.Resolve]
  D --> E[ChatClientFactory.Create<br/>por proveedor]
  C --> P[pipeline: telemetría → caché → uso → datos personales → fallback]
  P --> E
```

### Configuración con variables de entorno

Todo está en la sección `Gateway` de `appsettings.json` y se puede sobrescribir con variables de entorno, usando `__` como separador:

```bash
# Linux/macOS
export Gateway__Providers__local__Model=qwen3:8b
# Windows PowerShell
$env:Gateway__Providers__local__Model = "qwen3:8b"
```

El Curso 2 depende de esto para configurar el contenedor. **Los secretos nunca van en appsettings.json**: usa variables de entorno o `dotnet user-secrets` en local, y un almacén de secretos (AWS Secrets Manager, Azure Key Vault) en producción.

> **Detalle encontrado al construir este curso:** ids de modelo como `qwen3:1.7b` contienen `:`, que la configuración de .NET trata como separador de rutas. Un diccionario indexado por id de modelo se convierte en silencio en claves anidadas. Por eso `Prices` es una *lista* de `{ Model, InputPerMillion, … }` y no un diccionario.

## Lab

### Paso 02.1 — `ChatClientFactory.Create` (`Providers/ChatClientFactory.cs`)

Soporta `ollama`, `openai` (cualquier endpoint compatible con OpenAI) y `bedrock`. Construir el cliente de Bedrock es gratis y no usa la red; solo *llamarlo* cuesta dinero (Extensión E3).

<details><summary>Pista</summary><code>new OpenAIClient(new ApiKeyCredential(key), new OpenAIClientOptions { Endpoint = ... }).GetChatClient(model).AsIChatClient()</code></details>

### Paso 02.2 — `ModelRouter.Resolve` (`Providers/ModelRouter.cs`)

Los clientes piden un **alias** (`default`, `fast`), nunca un modelo de un proveedor. La lista de proveedores de la ruta está ordenada: el primero es el preferido y los demás son de respaldo (se usan en el Módulo 06).

### Paso 02.3 — `ChatMapping` (`Chat/ChatMapping.cs`)

Valida la entrada en el borde: rechaza el rol `tool` (los clientes no deben falsificar resultados de herramientas; es una ruta clásica de inyección) y exige que el último mensaje sea del usuario. El manejador de excepciones de `Program.cs` convierte `InvalidChatRequestException` en HTTP 400.

```bash
dotnet run tools/lab.cs -- check 02
```

### Míralo en vivo

```bash
dotnet run --project capstone/src/AiGateway
# en otra terminal:
curl -s localhost:5080/v1/chat -H "Authorization: Bearer dev-key-change-me" -H "Content-Type: application/json" \
  -d '{"messages":[{"role":"user","content":"Name 3 Mexican states. /no_think"}],"temperature":0}'
```

(En Windows PowerShell usa `curl.exe` y escapa las comillas, o usa el archivo `capstone/requests.http` en VS Code / Rider / Visual Studio.)

## Ejercicio con agente 02

Pídele a tu agente *"agrega soporte para un tipo de proveedor `azure-openai` en ChatClientFactory"*. No lo integres: revísalo. ¿Agregó la versión del paquete en un `.csproj` en lugar de `Directory.Packages.props` (contra AGENTS.md)? ¿Puso una key en un archivo de configuración? ¿Escribió una prueba? Al final descarta el cambio (`git restore .`).

*Respuesta de "predice primero":* un archivo (`ChatClientFactory`) más la configuración. Los endpoints, el middleware y las pruebas no cambian.

## Práctica de recuperación y tarjetas

- Responde las preguntas de [quiz.es.md](quiz.es.md) de memoria antes de abrir las respuestas (o usa el quiz del sitio web).
- Agrega las tarjetas de este módulo: en Anki, busca `tag:m02` y reactívalas, o repásalas en el sitio web.
- En la próxima sesión, empieza con el calentamiento del siguiente módulo.

## Para profundizar

- Documentación de Microsoft.Extensions.AI: https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai
- Gemini con el endpoint compatible con OpenAI (capa gratuita, Extensión E3): https://ai.google.dev/api/compatibility
