---
title: "10 · Operación"
module: M10
minutes: 450
---

# 10 · Operación: telemetría, señales doradas, releases seguros, incidentes

[English](../en/10-operate.md) · **Español**

## Calentamiento (intercalado a propósito)

1. Un pod está Running, no Ready, y tiene 0 reinicios. ¿Qué probe falla?
2. ¿Qué comando de Helm 4 deshace el último upgrade?
3. ¿Qué palabra clave de GitLab CI le da a un job de despliegue un botón de "play"?
4. ¿Dónde guarda las trazas el stack otel-lgtm de Compose?

<details><summary>Respuestas</summary>

1. Readiness.
2. `helm rollback <release>` (a la revisión anterior).
3. `when: manual` (dentro de una regla).
4. En Tempo.

</details>

## Por qué importa

Un gateway que "está arriba" puede estar lento, fallando para un modelo, o quemando dinero en tokens sin que nadie lo note. **Observabilidad** significa poder responder preguntas nuevas sobre el sistema en ejecución a partir de lo que emite, sin publicar código nuevo: *¿Qué peticiones están lentas? ¿Desde cuándo? ¿Cuánto costó esta llamada?* Después haces que los releases sean aburridos, y practicas los incidentes antes de que ocurran.

## Conceptos

- **Tres señales**: **métricas** (números baratos a lo largo del tiempo: tasas, latencias, costos), **trazas** (el recorrido de una petición, con el tiempo de cada paso: un *span* por paso) y **logs** (eventos con detalle). **OpenTelemetry (OTel)** es el estándar neutral para producir las tres. El gateway las exporta por **OTLP** cuando se define `OTEL_EXPORTER_OTLP_ENDPOINT`.
- **Convenciones semánticas de GenAI**: los nombres estándar de OTel para llamadas a modelos: `gen_ai.client.operation.duration`, `gen_ai.client.token.usage`, y atributos de span como `gen_ai.request.model`. Úsalos, y los dashboards y las herramientas entienden tus datos. El gateway agrega `gateway.cost` (USD) y `gateway.llm.requests{outcome}`.
- **Señales doradas**: **tráfico** (peticiones/s), **errores** (proporción de errores), **latencia** (p95, no el promedio) y **saturación** (qué tan lleno: CPU, memoria, cola). Para IA, agrega **costo por hora** y **tokens por petición**.
- **PromQL** básico: `rate(contador[5m])` es el crecimiento por segundo; `sum by (label) (…)` agrega; `histogram_quantile(0.95, sum by (le) (rate(x_bucket[5m])))` es el p95. Una **recording rule** guarda una consulta con un nombre; una **alerting rule** se dispara cuando una expresión se mantiene verdadera `for:` cierto tiempo. **promtool** las prueba con series sintéticas.
- **Rollouts seguros**: más de una réplica, `maxUnavailable: 0` / `maxSurge: 1`, readiness, un preStop con sleep y `minReadySeconds`. Un **PodDisruptionBudget** limita las interrupciones *voluntarias* (drains, upgrades). Revierte rápido e investiga después.
- **Incidentes**: primero restablece el servicio, luego busca las causas raíz. Un reporte **sin culpables** (blameless) pregunta qué permitió el *sistema*, y termina con acciones que prevengan la falla o la detecten antes.

```mermaid
flowchart LR
  gw[pods del gateway] -- OTLP :4317 --> col[colector OTel]
  subgraph lgtm[namespace observability: otel-lgtm]
    col --> prom[(Prometheus\nmétricas)] & tempo[(Tempo\ntrazas)] & loki[(Loki\nlogs)]
    graf[Grafana :3300]
  end
  prom & tempo & loki --> graf
```

<a id="lab-101"></a>

## Lab 10.1: telemetría (2 h) ★

Apunta el release `lab101` al colector del clúster, manda tráfico (algunas peticiones fallan a propósito, con `X-Mock-Fail`) y encuentra **la traza de una petición fallida** en Grafana (http://localhost:3300 → Explore → Tempo). Pega su trace ID en `trace-id.txt`.

- **Predice:** en la traza fallida, ¿qué span tiene el estado de error, y tiene conteo de tokens?

<a id="lab-102"></a>

## Lab 10.2: señales doradas y una alerta de costo (2 h) ★ compuerta

Escribe recording rules para la proporción de errores, la latencia p95 y el costo por hora, más dos alertas, y prueba la alerta de costo (disparándose *y* en silencio). El checker además corre sus propias pruebas ocultas contra tus reglas con datos conocidos, y tus consultas contra datos reales.

<a id="lab-103"></a>

## Lab 10.3: rollouts seguros (1.5 h) ★

El checker instala tus values, manda tráfico durante un upgrade (espera 0 errores), desaloja pods como lo haría un drain de nodo, publica un release que nunca queda listo, y al final ejecuta tu rollback de una línea.

<a id="lab-104"></a>

## Lab 10.4: game day (2 h) ★

Llega una alerta: "el chat y la búsqueda de documentos no funcionan desde el despliegue de las 02:50". Hay cuatro fallas independientes, y cada una esconde a la siguiente. Restablece el servicio solo con `kubectl`, tomando notas con la hora. Después escribe un `incident.md` sin culpables: resumen, impacto, línea de tiempo, una causa raíz por falla (con el comando que la demostró) y acciones a seguir.

## Preguntas de repaso

1. ¿Por qué p95 y no la latencia promedio?
2. Escribe el PromQL de la proporción de errores 5xx de la métrica HTTP estándar `http_server_request_duration_seconds_count` (label `http_response_status_code`), por `service_name`.
3. ¿Para qué sirve `for: 10m` en una alerta?
4. ¿Contra qué protege un PodDisruptionBudget, y contra qué no?
5. ¿Qué señal de telemetría abrirías primero para "*esta* petición de un cliente fue lenta"?
6. ¿Qué hace que un reporte de incidente sea sin culpables?

<details><summary>Respuestas</summary>

1. El promedio esconde la cola lenta que sienten los usuarios; el p95 dice "1 de cada 20 peticiones es más lenta que esto".
2. `sum by (service_name) (rate(http_server_request_duration_seconds_count{http_response_status_code=~"5.."}[5m])) / sum by (service_name) (rate(http_server_request_duration_seconds_count[5m]))`: errores entre todas las peticiones, ambos como tasas en la misma ventana y sumados por servicio.
3. Para disparar solo si la condición persiste, y evitar alertas por picos breves.
4. Contra interrupciones voluntarias (drains, desalojos, upgrades del clúster). No protege contra crashes ni caídas de nodos.
5. Las trazas: busca la traza de esa petición y mira qué span se llevó el tiempo.
6. Describe lo que el sistema permitió y cómo cambiar el sistema, no quién se equivocó.

</details>

**Lectura breve (en inglés):** [OTel GenAI semantic conventions](https://opentelemetry.io/docs/specs/semconv/gen-ai/) · [Prometheus querying basics](https://prometheus.io/docs/prometheus/latest/querying/basics/) · [Google SRE book: monitoring](https://sre.google/sre-book/monitoring-distributed-systems/) · [promtool unit tests](https://prometheus.io/docs/prometheus/latest/configuration/unit_testing_rules/)
