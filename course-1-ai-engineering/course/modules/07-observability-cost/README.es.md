# Módulo 07 — Observabilidad, costos y secretos

[English](README.md) · **Español**

**Tiempo:** ~4 h (dos sesiones) · **Pasos:** 07.1 registro de uso y costo (≈2 h) · 07.2 privacidad en la telemetría y ocultar secretos (≈1.5 h)

## Calentamiento

1. ¿Qué fallas activan el fallback? 2. ¿Por qué la clave de la caché incluye al cliente? 3. *Intercalada:* una prueba espera que el modelo diga exactamente "Hello, Ana!". ¿Qué está mal en esa prueba? (Módulo 01.)

## Por qué importa

"Los costos se duplicaron la semana pasada. ¿Qué equipo, qué modelo y por qué?" Si tu gateway no puede responder eso en un minuto, no está listo para producción. La observabilidad (trazas, métricas, logs) responde *qué pasó*; el seguimiento de costos responde *quién paga*. Lo difícil es hacer ambas cosas sin filtrar prompts ni keys.

## Predice primero

El gateway guarda una respuesta en caché y la sirve 100 veces. ¿Cuántas veces se le debe cobrar a ese cliente?

## Conceptos

### Dónde va el registro de uso

```
petición → OpenTelemetry → caché → registro de uso → ocultar datos personales → fallback → proveedor
```

El registro de uso va **dentro** de la caché, así solo ve llamadas reales al proveedor: los aciertos de caché no cuestan nada (respuesta a "predice primero": una vez). Va **fuera** del fallback, así registra el modelo que realmente respondió (`response.ModelId`).

Un `DelegatingChatClient` pasa todo al cliente interno; sobrescribe solo lo que necesites. En streaming, guarda las actualizaciones y combínalas al final con `updates.ToChatResponse()`: el uso llega en la última actualización.

### OpenTelemetry en 5 minutos

- **Trazas**: un árbol de **spans** (operaciones medidas) por petición: petición HTTP → llamada de chat → llamada HTTP al proveedor.
- **Métricas**: números agregados en el tiempo: peticiones/s, tokens/min, costo/día, percentiles de latencia.
- **Logs**: eventos, correlacionados con las trazas por trace id.
- `UseOpenTelemetry()` de MEAI emite spans y métricas con las **convenciones semánticas GenAI** (`gen_ai.request.model`, `gen_ai.usage.input_tokens`, …). Estas convenciones siguen en estado *Development* (no son estables) y en 2026 se movieron a su propio repositorio, así que los nombres pueden cambiar. Fija tus dashboards a la versión que probaste.
- El gateway agrega su propio medidor, `AiGateway`, con los contadores `gateway.tokens` y `gateway.cost` etiquetados por cliente y modelo.

Míralo con un dashboard local gratuito: el dashboard de .NET Aspire corre solo en Docker:

```bash
docker run --rm -it -p 18888:18888 -p 4317:18889 mcr.microsoft.com/dotnet/aspire-dashboard:latest
export OTEL_EXPORTER_OTLP_ENDPOINT=http://localhost:4317
dotnet run --project capstone/src/AiGateway
```

Abre http://localhost:18888 (el token de acceso aparece en el log del contenedor), haz algunos chats y busca los spans `chat qwen3:1.7b`. (Docker es opcional aquí; el Curso 2 lo usa para todo.)

### No registres el prompt

`EnableSensitiveData = true` guarda prompts y respuestas completos en los spans. Las trazas se guardan semanas y las leen muchas personas y herramientas, y los prompts contienen nombres, correos y contratos. Valor por defecto: **desactivado**; actívalo solo temporalmente, en desarrollo. El starter lo activa: ese es el paso 07.2.

### Secretos

- Nunca en `appsettings.json` ni en Git. En local usa variables de entorno o `dotnet user-secrets set "Gateway:Providers:cloud:ApiKey" "…"`. En producción, un almacén de secretos: AWS Secrets Manager o Azure Key Vault (el Curso 2 conecta uno).
- Los logs y mensajes de error filtran secretos ("401 para la key sk-…"). `SecretRedactor` oculta las keys configuradas y los formatos comunes de keys. El manejador de errores del gateway pasa cada mensaje por él.
- Rota las keys y da a cada cliente la suya, para revocar una sin afectar a los demás.

## Lab

- **07.1** `Observability/UsageTrackingChatClient.cs`: registra el uso en llamadas normales y en streaming, y actualiza los contadores.
- **07.2** `Observability/GatewayTelemetry.cs` (una línea, pero la prueba demuestra que importa) y `Observability/SecretRedactor.cs`.

```bash
dotnet run tools/lab.cs -- check 07
```

Luego `curl -s localhost:5080/v1/usage -H "Authorization: Bearer dev-key-change-me"` después de algunos chats.

## Ejercicio con agente 07

Pídele a tu agente *"agrega un endpoint de reporte de costo diario"*. Revísalo en concreto: ¿limita los datos al cliente (¿puede A ver a B?)? ¿Registra texto de prompts? ¿Usa `decimal` para el costo? Al final descarta el cambio.

## Práctica de recuperación y tarjetas

- Responde las preguntas de [quiz.es.md](quiz.es.md) de memoria antes de abrir las respuestas (o usa el quiz del sitio web).
- Agrega las tarjetas de este módulo: en Anki, busca `tag:m07` y reactívalas, o repásalas en el sitio web.

## Para profundizar

- Telemetría en MEAI: https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai#telemetry
- Convenciones semánticas GenAI de OpenTelemetry: https://opentelemetry.io/docs/specs/semconv/gen-ai/
