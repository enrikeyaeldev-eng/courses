---
title: "4 · Confiabilidad"
module: M4
minutes: 420
---

# 4 · Confiabilidad: probes, apagado, recursos, estado y el edge

[English](../en/04-reliability.md) · **Español**

## Calentamiento

1. ¿Por qué `dotnet restore` debe ir antes de `COPY . .` en un Dockerfile?
2. ¿Cuál es el primer comando del orden de depuración en Kubernetes, y cuál es el segundo?
3. Tu Service no tiene endpoints pero los pods están Running. ¿Qué revisas?

<details><summary>Respuestas</summary>

1. Para que la capa lenta del restore siga en caché aunque cambie el código.
2. `kubectl get`, luego `kubectl describe` (Events).
3. Si los pods están Ready, y si el selector del Service coincide con las labels de los pods.

</details>

## Por qué importa

Una demo funciona cuando nada sale mal. Producción trata sobre todo de los momentos en que algo sí sale mal: un arranque lento, un despliegue, un nodo drenado por mantenimiento, un pico de memoria, un pod de base de datos movido a otro nodo. Este módulo le da al gateway las cuatro cosas que convierten esos momentos en eventos sin importancia. Además lo pone detrás de una entrada real, la **Gateway API**, que reemplaza a ingress-nginx (retirado).

## Conceptos

**Tres probes, tres preguntas** (cada una es una llamada HTTP que hace el kubelet):

| Probe | Pregunta | Si falla | Ruta en el gateway |
|---|---|---|---|
| startup | "¿Ya terminó de arrancar?" | sigue esperando, hasta `failureThreshold × periodSeconds` | `/healthz` |
| readiness | "¿Debe recibir tráfico *ahora*?" | se saca de los endpoints del Service (sin reinicio) | `/readyz` (revisa también el modelo y la BD vectorial) |
| liveness | "¿Está atorado sin remedio?" | se reinicia el contenedor | `/healthz` (¡nunca revises dependencias aquí!) |

**Apagado ordenado.** Cuando se borra un pod pasan dos cosas *al mismo tiempo*: se saca de los endpoints y recibe SIGTERM. Un **preStop con sleep** corto lo mantiene atendiendo mientras los routers se actualizan. Luego la app deja de aceptar peticiones nuevas y termina las abiertas (**drain**). Todo debe caber en `terminationGracePeriodSeconds`, o el pod se mata (SIGKILL).

**Requests y limits.** El **request** es lo que el scheduler reserva en un nodo, y es la base contra la que el HorizontalPodAutoscaler (HPA) mide el uso. El **limit** es un techo duro: pasarse del limit de *memoria* mata el contenedor (OOMKilled). Este curso pone límite de memoria y no de CPU, porque los límites de CPU frenan a los servicios sensibles a la latencia.

**StatefulSet.** Pods con nombres estables (`qdrant-0`) y un **PersistentVolumeClaim** por pod (desde `volumeClaimTemplates`), que se conserva cuando se borra el pod.

**Gateway API.** La puerta de entrada del clúster, separada por roles: el equipo de plataforma es dueño del **Gateway** (listeners y puertos), y los equipos de aplicaciones son dueños de los **HTTPRoutes** (hostnames, rutas, backends, timeouts). El curso usa Traefik como implementación. ingress-nginx se retiró en marzo de 2026, y Gateway API es su sucesor.

```mermaid
sequenceDiagram
  participant K as Kubernetes
  participant E as Endpoints/Gateway
  participant P as Pod
  K->>E: saca el pod de los endpoints
  K->>P: preStop: sleep 5s
  Note over P: sigue atendiendo mientras los routers se actualizan
  K->>P: SIGTERM
  P->>P: readiness=false, termina peticiones abiertas (drain)
  P-->>K: exit 0 (antes de que se acabe la gracia)
```

<a id="lab-41"></a>

## Lab 4.1: probes y apagado ordenado (2 h) ★ compuerta

El gateway está configurado para tardar 25 s en arrancar (`Chaos__StartupDelaySeconds`). Con las probes del starter, lo matan antes de que esté listo. Agrega una startup probe con suficiente margen, readiness y liveness en las rutas correctas, un preStop con sleep y un periodo de gracia mayor que preStop + drain.

- **Predice:** con solo una liveness probe (`initialDelaySeconds: 5`, `failureThreshold: 3`, `periodSeconds: 5`), ¿cuántos segundos sobrevive un arranque de 25 segundos?

<a id="lab-42"></a>

## Lab 4.2: recursos y autoescalado (2 h) ★

Define requests y un límite de memoria, y agrega un HPA de 2 a 5 réplicas al 70 % de CPU. El add-on metrics-server da los números (`kubectl top pods`).

<a id="lab-43"></a>

## Lab 4.3: una base de datos vectorial con estado (1.5 h) ★

Corre Qdrant como StatefulSet con un Service headless y un volumen por pod. El checker guarda un documento, borra `qdrant-0` y verifica que el documento siga ahí.

<a id="lab-44"></a>

## Lab 4.4: Gateway API (1.5 h) ★ compuerta

Escribe el `Gateway` compartido (listener en el puerto 8000 del namespace `gateway-system`) y un `HTTPRoute` para `lab44.localhost`. El tráfico entra por `http://localhost:8088`. Pruébalo con `curl -H 'Host: lab44.localhost' http://127.0.0.1:8088/healthz`. (Los navegadores resuelven `*.localhost` a tu máquina, así que http://lab44.localhost:8088 también funciona ahí.)

- `kubectl describe httproute …` → las condiciones **Accepted** y **ResolvedRefs** te dicen si la ruta quedó conectada y si el backend existe.

## Preguntas de repaso

1. ¿Qué probe *nunca* debe revisar la base de datos, y por qué?
2. ¿Qué le pasa a un pod cuya readiness probe falla? ¿Y uno cuya liveness falla?
3. Ordena estos pasos y di para qué sirve cada uno: SIGTERM, preStop, salida de los endpoints, SIGKILL.
4. ¿Entre qué divide el HPA para calcular "70 % de CPU"?
5. ¿Qué sobrevive cuando borras `qdrant-0`, y por qué?
6. En el modelo de roles de Gateway API, ¿quién es dueño del Gateway y quién de los HTTPRoutes?
7. Tu ruta muestra `ResolvedRefs: False`. ¿Qué está mal?

<details><summary>Respuestas</summary>

1. Liveness. Si la base de datos está caída, reiniciar todos los pods del gateway no arregla nada y convierte una caída en dos.
2. Si falla readiness: se saca de los endpoints, sin reinicio. Si falla liveness: se reinicia el contenedor.
3. La salida de los endpoints y el preStop empiezan juntos; el preStop corre hasta el final, luego SIGTERM dispara el drain, y SIGKILL solo llega si se acaba el periodo de gracia.
4. Entre el **request** de CPU de los pods.
5. El PersistentVolumeClaim `data-qdrant-0` y su volumen. El StatefulSet vuelve a crear el pod con el mismo nombre, y ese pod se conecta de nuevo al volumen.
6. El equipo de plataforma es dueño del Gateway; los equipos de aplicaciones, de sus HTTPRoutes.
7. La referencia al backend está mal: no existe ese Service, o el puerto es incorrecto (debe ser el puerto del *Service*).

</details>

**Lectura breve (en inglés):** [Probes](https://kubernetes.io/docs/tasks/configure-pod-container/configure-liveness-readiness-startup-probes/) · [Gateway API concepts](https://gateway-api.sigs.k8s.io/docs/concepts/api-overview/)
