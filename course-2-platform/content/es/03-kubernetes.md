---
title: "3 · Fundamentos de Kubernetes"
module: M3
minutes: 390
---

# 3 · Fundamentos de Kubernetes

[English](../en/03-kubernetes.md) · **Español**

## Calentamiento

1. En Compose, ¿cómo encuentra un servicio a otro?
2. ¿Para qué sirve un volumen con nombre?
3. ¿Qué instrucción del Dockerfile decide qué proceso ejecuta el contenedor?

<details><summary>Respuestas</summary>

1. Por el nombre del servicio, que es un nombre DNS en la red del proyecto.
2. Para datos que deben sobrevivir a que el contenedor se vuelva a crear, como una base de datos.
3. `ENTRYPOINT` (con `CMD` como argumentos por defecto).

</details>

## Por qué importa

Compose corre contenedores en *una* máquina y no hace nada cuando uno muere a las 3 a. m. **Kubernetes** los corre en muchas máquinas y trabaja sin parar para que la realidad coincida con lo que declaraste: "2 copias del gateway, accesibles con este nombre". Ese ciclo (*estado deseado → observar → corregir*) es la idea detrás de todo lo que sigue en el curso, incluidos Helm, Argo CD y Terraform.

## Conceptos

- **Clúster** = un **plano de control** (el API server, el scheduler, y controladores que ejecutan los ciclos de reconciliación) + **nodos** (máquinas que corren contenedores). Hablas con el API server mediante `kubectl`. El curso usa **kind** ("Kubernetes in Docker"): un clúster real cuyos nodos son contenedores de Docker.
- **Pod**: la unidad más pequeña, uno o más contenedores que comparten una dirección de red. Los pods son desechables.
- **Deployment**: "mantén N pods idénticos corriendo a partir de esta plantilla". Crea un **ReplicaSet**, que crea los pods. Si cambias la plantilla, despliega pods nuevos de forma gradual.
- **Labels y selectores**: etiquetas clave/valor en los objetos. Un Service o un Deployment encuentra sus pods mediante un **selector**. Si una letra está mal, nada coincide, y nada te avisa.
- **Service**: un nombre y una IP virtual estables delante de un conjunto cambiante de pods (sus **endpoints**). DNS: `<servicio>.<namespace>.svc.cluster.local`, o solo `<servicio>` desde el mismo namespace.
- **Namespace**: una carpeta para objetos. Cada lab tiene el suyo (`lab-3-1`, …).
- **ConfigMap / Secret**: configuración que inyectas como variables de entorno o archivos. Un Secret solo está **codificado en base64, no cifrado**: quien pueda leer Secrets en ese namespace puede leer el valor. Protégelo con RBAC (permisos) y, en clústeres reales, con cifrado en reposo.

```mermaid
flowchart LR
  kubectl --> api[API server]
  api --> d[Deployment ai-gateway\nreplicas: 2] --> rs[ReplicaSet] --> p1[pod] & p2[pod]
  s[Service ai-gateway\nselector app=ai-gateway] -.endpoints.-> p1 & p2
```

**Orden de depuración, para toda la vida:** `kubectl get` (¿en qué estado está?) → `kubectl describe` (los Events: ¿*por qué*?) → `kubectl logs` (¿qué dijo la app?) → `kubectl get endpointslices` (¿está conectado el Service?).

<a id="lab-31"></a>

## Lab 3.1: clúster y primer deployment (2.5 h) ★

`course cluster up` crea el clúster kind y el registry local (≈2 min, solo una vez). Luego `course start 3.1` y completa `deployment.yaml` y `service.yaml` para 2 réplicas del gateway en el namespace `lab-3-1`.

- **Predice:** borras uno de los dos pods con `kubectl delete pod …`. ¿Qué pasa en menos de 10 segundos? Ejecútalo y obsérvalo con `kubectl get pods -w`.
- Llega al Service desde tu máquina con `kubectl -n lab-3-1 port-forward svc/ai-gateway 8080:80`.

<a id="lab-32"></a>

## Lab 3.2: break-fix triple (2 h) ★ compuerta

Tres servicios, tres fallas clásicas, todo en `lab-3-2`. No leas el YAML primero: empieza con `kubectl get pods,svc,endpointslices -n lab-3-2` y sigue el orden de depuración. Estados típicos: **ImagePullBackOff** (el nombre o el tag de la imagen está mal, o el registry no responde), **CrashLoopBackOff** (la app arranca y termina; lee `logs --previous`), y **Running pero sin tráfico** (el selector no coincide con las labels). Arregla los tres y escribe `diagnosis.md`.

<a id="lab-33"></a>

## Lab 3.3: configuración y secretos (2 h) ★

Mueve la configuración del gateway a un ConfigMap (`envFrom`), y su API key a un Secret creado *de forma imperativa* (`kubectl create secret generic …`), para que el valor nunca esté en un archivo que subas al repo. El checker espera **401 sin la key y 200 con ella**.

- **Predice:** editas el ConfigMap. ¿Los pods en ejecución ven el valor nuevo? (Pista: las variables de entorno se leen al iniciar el proceso.)

## Preguntas de repaso

1. ¿Qué crea un Deployment, y qué crea a su vez ese objeto?
2. Un Service no tiene endpoints. ¿Cuáles son las dos causas más probables?
3. ¿Qué estado de pod significa "la app arranca y termina una y otra vez", y qué comando muestra los logs de la ejecución *anterior*?
4. ¿Por qué un Secret de Kubernetes no es "seguro" por sí solo?
5. ¿Cómo llega un pod del namespace `a` al Service `qdrant` del namespace `b`?
6. Cambiaste un ConfigMap que se usa con `envFrom`. ¿Qué tiene que pasar para que la app lo vea?

<details><summary>Respuestas</summary>

1. Un ReplicaSet, que crea los pods.
2. El selector no coincide con las labels de los pods, o los pods no están Ready.
3. CrashLoopBackOff; `kubectl logs <pod> --previous`.
4. Solo está en base64. Cualquiera que pueda leerlo por la API, o leer etcd sin cifrado en reposo, obtiene el valor.
5. `http://qdrant.b.svc.cluster.local:<puerto>` (o `qdrant.b`).
6. Los pods deben reiniciarse (`kubectl rollout restart deploy/…`). Helm y Kustomize lo automatizan con un checksum o un sufijo hash.

</details>

**Lectura breve (en inglés):** [Workloads](https://kubernetes.io/docs/concepts/workloads/) · [Debug pods](https://kubernetes.io/docs/tasks/debug/debug-application/debug-pods/)
