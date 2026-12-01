# Módulo 06 — Núcleo del gateway: ruteo, fallback, límites de peticiones y caché

[English](README.md) · **Español**

**Tiempo:** ~7 h (tres sesiones) · **Pasos:** 06.1 fallback (≈2.5 h) · 06.2 límite de peticiones por cliente (≈2 h) · 06.3 política de caché (≈1.5 h)

## Calentamiento

1. ¿Qué devuelve `ModelRouter.Resolve("fast")` y en qué orden? 2. ¿Por qué hay que marcar como no confiables las herramientas MCP de terceros? 3. ¿Basta `Temperature = 0` para que las salidas sean idénticas? ¿Por qué no?

## Por qué importa

Estas son las funciones que hacen que valga la pena tener un gateway. Sin ellas, cada equipo reimplementa los reintentos, sufre throttling y paga dos veces por la misma respuesta. También son las funciones que el Curso 2 somete a pruebas de carga y que el Curso 3 ataca.

## Predice primero

1. El proveedor A devuelve HTTP 400 "invalid request". ¿Debe el gateway intentar con el proveedor B?
2. Dos clientes distintos hacen exactamente la misma pregunta con temperatura 0. ¿Puede el segundo recibir la respuesta en caché del primero?

## Conceptos

### Fallback: solo en fallas *transitorias*

```mermaid
flowchart TD
  R[Petición] --> A{Proveedor 1}
  A -- OK --> Done[Respuesta]
  A -- transitoria: sin conexión, 408, 429, 5xx, timeout --> B{Proveedor 2}
  A -- error del cliente: 400, 401, 404, argumentos inválidos --> Fail[Fallar rápido]
  B -- OK --> Done
  B -- transitoria --> All[AllProvidersFailedException → 503]
```

Un 400 va a fallar en todas partes: reintentarlo en otro lado solo multiplica costo y latencia. Que el cliente cancele tampoco es una falla: detente de inmediato. En streaming solo se puede hacer fallback **antes del primer fragmento** (lee el `GetStreamingResponseAsync` que ya viene hecho).

El fallback cambia *qué modelo* respondió. Regístralo y evalúa también el modelo de respaldo (Módulo 09). "Respondió" no es lo mismo que "respondió bien".

### Límite de peticiones (rate limiting)

ASP.NET Core trae un limitador integrado (`System.Threading.RateLimiting`). Un **token bucket** (cubeta de fichas) tiene *N* fichas y cada petición toma una. Las fichas se rellenan a un ritmo constante. Así permites ráfagas cortas de hasta *N* y un promedio sostenido igual al ritmo de recarga. **Particiona** por cliente para que un equipo ruidoso no deje sin servicio a los demás. Rechaza con **429** y una cabecera **`Retry-After`**: los clientes bien hechos esperan exactamente ese tiempo.

Los gateways reales también limitan **tokens por minuto**, no solo peticiones, porque una petición puede costar 100 veces más que otra. Es una buena extensión una vez que el Módulo 07 lleve la cuenta de tokens.

### Caché

`DistributedCachingChatClient` (MEAI) genera una clave a partir de los mensajes y las opciones, y guarda las respuestas en cualquier `IDistributedCache` (memoria aquí, Redis en el Curso 2). Lo difícil es la **política**:

- Solo peticiones deterministas (temperatura 0). Quien pide temperatura 0.8 *quiere* variedad.
- Nunca peticiones con herramientas: la respuesta depende del mundo exterior (la hora, los precios).
- Nunca entre clientes distintos. Una caché compartida que le devuelve al equipo B la respuesta del equipo A es una **fuga de datos**. El `PolicyCachingChatClient` que ya viene hecho agrega el id del cliente a la clave; tu `CachePolicy` decide *si* se guarda.
- Permite que el cliente lo desactive por petición.

La **caché semántica** (por significado, con embeddings) aumenta los aciertos pero devuelve respuestas *equivocadas* cuando dos preguntas se parecen pero no son iguales ("política de reembolsos para México" vs "…para Canadá"). Trátala como una optimización que debes evaluar, no como un valor por defecto.

## Lab

- **06.1** `Routing/FallbackChatClient.cs`: `IsTransient` y `GetResponseAsync`.
- **06.2** `Routing/RateLimitPolicy.cs`: devuelve una partición token-bucket por cliente (el starter no tiene ningún límite).
- **06.3** `Routing/CachePolicy.cs`: las cuatro reglas.

```bash
dotnet run tools/lab.cs -- check 06
```

### Míralo en vivo

```bash
# Fallback: apunta "local" a un puerto equivocado y llama al alias "resilient":
export Gateway__Providers__local__Endpoint=http://localhost:9999   # roto a propósito
dotnet run --project capstone/src/AiGateway
curl -s localhost:5080/v1/chat -H "Authorization: Bearer dev-key-change-me" -H "Content-Type: application/json" \
  -d '{"model":"resilient","messages":[{"role":"user","content":"hi /no_think"}]}'
# El log muestra una advertencia para "local" y la respuesta viene de qwen3:0.6b.
```

Límite de peticiones: el cliente de desarrollo permite 30 por minuto. Envía 35 rápido (`for i in $(seq 35); do curl -s -o /dev/null -w "%{http_code} " …; done`) y busca los `429`.

## Ejercicio con agente 06

Pídele a tu agente: *"Agrega al limitador un presupuesto de tokens por minuto por cliente."* Revísalo con la lista de revisión del Módulo 11 (puedes adelantarte: está en `solutions/11.1/AGENTS.md`). El error típico: cuenta los tokens *después* de la llamada, así que una petición enorme igual pasa. ¿Es aceptable? Escribe tu decisión y la razón.

## Práctica de recuperación y tarjetas

- Responde las preguntas de [quiz.es.md](quiz.es.md) de memoria antes de abrir las respuestas (o usa el quiz del sitio web).
- Agrega las tarjetas de este módulo: en Anki, busca `tag:m06` y reactívalas, o repásalas en el sitio web.

## Para profundizar

- Middleware de rate limiting en ASP.NET Core: https://learn.microsoft.com/aspnet/core/performance/rate-limit
- Caché en MEAI: https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai#caching
