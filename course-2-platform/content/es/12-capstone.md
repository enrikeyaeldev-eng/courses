---
title: "12 · Proyecto final"
module: Capstone
minutes: 300
---

# 12 · Proyecto final: de un commit a un gateway observable y con forma de producción

[English](../en/12-capstone.md) · **Español**

## Calentamiento (de todo el curso)

1. ¿Qué convierte un escaneo en una compuerta?
2. ¿Cómo sabe un job posterior el digest que construyó un job anterior?
3. ¿Qué backend de Terraform guarda el estado en el clúster, y qué usa como lock?
4. ¿Qué label hace que un namespace quede sujeto a los guardrails del curso?
5. ¿Qué dos valores le dicen al gateway a dónde y con qué nombre enviar la telemetría?

<details><summary>Respuestas</summary>

1. Una salida distinta de cero si hay hallazgos (`--exit-code 1`), con los jobs siguientes dependiendo de él.
2. Con un artifact de reporte `dotenv` (`IMAGE_DIGEST=…`) y `needs:`.
3. El backend `kubernetes`; un Lease.
4. `course.platform/guardrails=enforced`.
5. `OTEL_EXPORTER_OTLP_ENDPOINT` y `OTEL_SERVICE_NAME` (en el chart: `otel.endpoint`, `otel.serviceName`).

</details>

## Lo que construyes

```mermaid
flowchart LR
  commit((git commit)) --> ut[unit-tests\nJUnit] --> bi[build-image\npush :sha, digest en dotenv] --> sc[scan-image\ncompuerta Trivy]
  infra[infra\nterraform apply\nbackend kubernetes] --> dep
  sc --> dep[deploy ▶ manual\nhelm --rollback-on-failure\nimage@digest] --> sm[smoke\nhelm test + chat 200]
  dep --> run[(namespace capstone\nquota · secret · guardrails)]
  run -- OTLP --> lgtm[Grafana: trazas + métricas]
```

<a id="lab-121"></a>

## Lab 12.1: el proyecto final (5 h) ★

`course start 12.1` te da un repositorio con el gateway, el chart, `REQUIREMENTS.md` (en inglés) y dos variables locales de CI (`KUBE_CONFIG` como archivo y `GATEWAY_API_KEY`). Hay mucho menos andamiaje que en los labs: cada requisito apunta al lab donde ya lo hiciste. Avanza job por job:

```bash
gitlab-ci-local unit-tests
gitlab-ci-local build-image scan-image
gitlab-ci-local infra
gitlab-ci-local --manual deploy deploy smoke
course check 12.1
```

El checker lee tu pipeline, inspecciona el estado de Terraform y el namespace, llama al gateway a través del edge con y sin la key, ejecuta `helm test`, y encuentra las métricas y trazas de tu servicio.

## Después: cambia al gateway del Curso 1

El sentido de la serie es que *tu* gateway corra en *tu* plataforma. [CAPSTONE.es.md](../../CAPSTONE.es.md) lista las diferencias: las rutas de las probes, la ruta `/v1/chat`, los modelos de Ollama y la configuración de los clientes de la API. También te da el Dockerfile y los values de Helm listos en `platform/course1/`. Corre el mismo pipeline con tu gateway y déjalo en verde.

## Antes de terminar el curso

- Ejecuta `course progress`, y `course review` hasta que no quede ninguna tarjeta pendiente.
- Escribe tres oraciones con tus propias palabras: ¿qué pasa, paso a paso, entre `git push` y que un token llegue a un usuario? Es la pregunta de entrevista, y el proyecto final es tu respuesta.
- Siguientes pasos opcionales: el módulo de AWS (módulo 9) para correr todo esto en EKS, el examen CKAD (este curso cubre sus dominios; ver `design.md`, Apéndice C), y el Curso 3, que ataca esta plataforma.
