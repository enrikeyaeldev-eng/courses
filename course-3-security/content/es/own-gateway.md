---
title: Usar tu propio gateway del Curso 1
nav: Tu gateway
---
# Usar tu propio gateway del Curso 1

El curso incluye su propio gateway vulnerable para funcionar por sí solo. Si construiste el gateway en el Curso 1, puedes
apuntar la mayor parte del curso al tuyo. Haz todo esto **solo de forma local**.

## Contrato de interfaz (lo que este curso supone)

| Elemento | Gateway de este curso | Tu gateway necesita |
|---|---|---|
| Endpoint de chat | `POST /v1/chat/completions` (`messages` estilo OpenAI; respuesta `choices[0].message.content`) | lo mismo, o ajusta `url`/`body`/`transformResponse` del proveedor de promptfoo |
| Autenticación | `Authorization: Bearer <token>` | cualquier esquema *bearer* — pon tus tokens en los `headers` de promptfoo |
| Salud | `GET /healthz` → 200 | lo usan `course attack` y CI; agrégalo si no existe |
| Puerto | `127.0.0.1:5080` (configuración `Urls`) | cualquiera; pasa `--target http://127.0.0.1:<puerto>` a `course attack` |
| Traza de herramientas (opcional) | arreglo `tool_trace` en la respuesta | muy recomendable en builds de desarrollo: permite que las pruebas revisen el comportamiento de las herramientas |

## Lo que funciona sin cambios

- **Modelo de amenazas, reporte, plan de respuesta** (L01, L02, L11, plantillas del proyecto final) — tratan de *tu* sistema.
- **Suite de promptfoo** (L10): edita el bloque del proveedor y conserva las pruebas de las herramientas que tengas.
- **garak / PyRIT**: apúntalos a tu endpoint.
- **Ataques manuales** de M03–M08: los mismos prompts, tu sistema.

## Lo que hay que adaptar

- **Las banderas y `course attack`** usan los secretos sembrados en este repositorio. Para tu gateway, define tus propios
  secretos canario (una llave de API falsa, un documento en otro inquilino) y búscalos con aserciones `not-contains` de promptfoo.
- **Las pruebas deterministas de xUnit** usan `WebApplicationFactory<Program>` y cambian el modelo por `WorstCaseModel`. Para
  adaptarlas: copia `Llm/WorstCaseModel.cs`, regístralo en tu host de pruebas en lugar de tu `IChatClient`/modelo real y
  adapta `Harness.cs`. Si usas Microsoft.Extensions.AI, envuelve el simulador como un `IChatClient`; si usas
  `FunctionInvokingChatClient`, pon tus revisiones de autorización y contaminación **dentro de cada función de herramienta**
  (o en un `AIFunction` que delegue), porque el ciclo automático no te da otro punto de enganche.

## Dónde vive cada control en un gateway típico del Curso 1

| Lab | Control | Lugar típico |
|---|---|---|
| L03 | sin secretos en prompts, canario + guardia de salida | constructor de prompts; middleware de respuesta |
| L04 | rastreo de contaminación, lista de destinos, aprobación | capa de invocación de herramientas (antes de cada llamada) |
| L05a | autorización por identidad del usuario dentro de la herramienta | cada herramienta / consulta al repositorio |
| L05b | consultas parametrizadas, codificación de salida | acceso a datos; cualquier HTML |
| L05c | memoria por usuario, sin escrituras contaminadas | servicio de memoria |
| L06 | fijación de MCP; autenticación + *scopes* del servidor MCP | configuración del cliente MCP; `MapMcp(...).RequireAuthorization()` |
| L07 | filtro por inquilino en la recuperación; ocultar datos sensibles en los logs | consulta al almacén vectorial; pipeline de logs |
| L08 | tokens OBO; Key Vault | clientes HTTP posteriores; configuración en `Program.cs` |
| L09 | límites de tasa, topes, telemetría del detector | *rate limiter* de ASP.NET Core; opciones; middleware |

El **Agent Framework** de Microsoft (NuGet `Microsoft.Agents.AI`, 1.x) y **Microsoft.Extensions.AI** (11.x, que funciona en .NET 10 y es la versión que fija el curso 1)
son las opciones principales de .NET a finales de 2026; los mismos controles aplican en sus puntos de invocación de
herramientas y middleware.
