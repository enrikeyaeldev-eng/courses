---
title: "6 · Empaquetado y entrega"
module: M6
minutes: 510
---

# 6 · Empaquetado y entrega: Helm, Kustomize, kapp, Argo CD

[English](../en/06-packaging.md) · **Español**

## Calentamiento

1. ¿Qué probe saca un pod del tráfico sin reiniciarlo?
2. ¿Qué le hace un taint a los pods que no lo toleran?
3. ¿Qué significa `maxUnavailable: 0` durante un rollout? (Lo verás de nuevo en el módulo 10.)

<details><summary>Respuestas</summary>

1. Readiness.
2. No se programan en ese nodo (NoSchedule).
3. No se quita ningún pod listo hasta que su reemplazo esté listo.

</details>

## Por qué importa

A estas alturas el gateway necesita un Deployment, un Service, un HTTPRoute, tal vez un HPA y un PDB, y una versión distinta de cada uno para dev y prod. Copiar y pegar YAML por ambiente se desincroniza en una semana. Este módulo te da las dos formas principales de describir la app una vez y variarla con seguridad (plantillas de **Helm**, overlays de **Kustomize**). También cubre dos formas de *aplicarla*: **kapp**, que trata un conjunto de archivos como una sola aplicación, y **Argo CD**, que mantiene el clúster igual a lo que hay en Git o en un registry (GitOps).

## Conceptos

- **Chart de Helm**: plantillas más `values.yaml` (valores por defecto). `helm install/upgrade` genera los manifiestos con tus valores y crea un **release** con **revisiones** numeradas, así que puedes hacer `helm rollback`. `helm lint`, `helm template` (genera localmente) y `helm test` (ejecuta los pods de prueba del chart) son tu ciclo de feedback.
- **Helm 4** (actual): usa server-side apply por defecto; `--rollback-on-failure` reemplaza a `--atomic`; y `--wait` ahora elige una estrategia (`--wait` solo = `watcher`). Helm 3 recibe parches de seguridad hasta febrero de 2027.
- **Los values son una API.** Cada valor que expones es una promesa. Prefiere pocos valores con sentido (`route.hostname`) a exponer YAML crudo.
- **Kustomize** (integrado en `kubectl -k`): una **base** de YAML simple más **overlays** que la parchean por ambiente. No hay plantillas. Los generadores agregan un sufijo hash del contenido a los ConfigMaps, así que un cambio de configuración reinicia los pods solo.
- **kapp** (Carvel): `kapp deploy -a app -f dir/` muestra un diff, espera a que todo esté listo y **borra los objetos que quitaste de los archivos**, cosa que `kubectl apply` nunca hace.
- **GitOps / Argo CD**: un controlador dentro del clúster trae el estado deseado (de Git o de un registry OCI) y lo sincroniza. Con `selfHeal`, los cambios manuales se revierten. Argo CD corre en cerca del 60 % de los clústeres de la encuesta de usuarios de la CNCF de 2025.

```mermaid
flowchart LR
  subgraph Helm
    v[values-prod.yaml] --> t[templates] --> r1[YAML generado]
  end
  subgraph Kustomize
    b[base/] --> o[overlays/prod\nparches] --> r2[YAML generado]
  end
  r1 & r2 --> apply{{kubectl / helm / kapp / Argo CD}} --> cluster[(clúster)]
```

<a id="lab-61"></a>

## Lab 6.1: un chart de Helm para el gateway (3 h) ★ compuerta

El chart del starter funciona pero tiene valores fijos. Haz configurables `replicaCount`, la imagen (tag *o* digest, con el `appVersion` del chart por defecto) y las probes, y escribe la plantilla del HTTPRoute. Tu ciclo más rápido no necesita clúster: `helm template t ./ai-gateway --set … | less`. Luego instálalo y ejecuta `helm test`.

- **Predice:** pones `autoscaling.enabled=true`. ¿Por qué la plantilla debe *omitir* entonces `replicas`?

<a id="lab-62"></a>

## Lab 6.2: actualizar, probar, revertir (1.5 h) ★ compuerta

Actualiza un release en ejecución a 1.1.0 con todos los valores en un archivo, revisa el cambio antes, ejecuta `helm test`, y luego publica un release cuyos pods nunca quedan listos, y deja que Helm 4 lo revierta solo en menos de 60 segundos. `helm history` cuenta la historia.

<a id="lab-63"></a>

## Lab 6.3: overlays de Kustomize (1.5 h) ★

Una base, dos overlays. Dev tiene 1 réplica, sin latencia falsa y su propio hostname. Prod tiene 3 réplicas, imagen 1.1.0, un límite de memoria de 512 Mi, un PDB y el hostname real. La base debe quedar neutral, sin nada de ningún ambiente.

<a id="lab-64"></a>

## Lab 6.4: kapp (0.5 h, opcional)

Despliega la versión 1 (con un ConfigMap viejo), luego la versión 2 sin él, y mira cómo kapp lo borra.

<a id="lab-65"></a>

## Lab 6.5: GitOps con Argo CD desde un chart OCI (2 h, opcional)

El setup sube el chart a `oci://localhost:5001/charts` e instala Argo CD. Tú escribes la política de sincronización de la Application. El checker escala tu Deployment a 0 a espaldas de Argo CD, y espera que lo regrese.

## Preguntas de repaso

1. ¿Qué diferencia hay entre `helm template` y `helm install --dry-run=server`?
2. Nombra dos cambios de Helm 4 que afectan comandos que encontrarás en tutoriales viejos.
3. ¿Cuándo elegirías Kustomize en vez de Helm, y cuándo al revés?
4. ¿Por qué el nombre de un ConfigMap generado por Kustomize termina en un hash?
5. ¿Qué hace kapp que `kubectl apply -f dir/` no hace?
6. Con GitOps, ¿cómo llega un cambio a producción, y qué pasa con un `kubectl edit` en producción?

<details><summary>Respuestas</summary>

1. `template` genera localmente, sin clúster. `--dry-run=server` además manda los objetos al API server para validación y admisión, sin guardarlos.
2. `--atomic` → `--rollback-on-failure`; `--wait` recibe una estrategia (watcher, legacy o hookOnly); server-side apply es el valor por defecto.
3. Kustomize para tus propias apps cuando basta con YAML simple y parches pequeños. Helm para *distribuir* un paquete configurable, o cuando necesitas lógica y un historial de releases con rollback.
4. El hash cambia cuando cambia el contenido, así que cambia la referencia en el Deployment y los pods se reinician con la configuración nueva.
5. Trata el conjunto como una sola aplicación: muestra un diff, espera a que esté listo y borra los objetos que quitaste de los archivos.
6. Mediante un commit (o una versión nueva del chart) que el controlador sincroniza. Un cambio manual se reporta como drift y, con selfHeal, se revierte.

</details>

**Lectura breve (en inglés):** [Helm chart best practices](https://helm.sh/docs/chart_best_practices/) · [Kustomize](https://kubectl.docs.kubernetes.io/references/kustomize/) · [Argo CD auto sync](https://argo-cd.readthedocs.io/en/stable/user-guide/auto_sync/)
