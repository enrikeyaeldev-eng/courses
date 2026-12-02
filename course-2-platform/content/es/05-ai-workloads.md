---
title: "5 · Cargas de trabajo de IA"
module: M5
minutes: 330
---

# 5 · Qué tienen de distinto las cargas de trabajo de IA

[English](../en/05-ai-workloads.md) · **Español**

## Calentamiento

1. ¿Qué debe ser menor que `terminationGracePeriodSeconds`?
2. En Gateway API, ¿dónde se define un timeout por ruta?
3. Se borra un pod de un StatefulSet. ¿Qué conserva sus datos?

<details><summary>Respuestas</summary>

1. El sleep del preStop más el tiempo de drain de la app.
2. En la regla del HTTPRoute: `timeouts.request`.
3. Su PersistentVolumeClaim, creado desde `volumeClaimTemplates`.

</details>

## Por qué importa

Una petición web típica tarda 50 ms. Una llamada a un modelo tarda de 2 a 60 segundos, y una respuesta en streaming mantiene la conexión abierta varios minutos. Los valores por defecto pensados para apps web, como timeouts de proxy de 10–30 s y periodos de gracia de 30 s, cortan esas peticiones a media frase. Además, los modelos necesitan hardware especial (GPUs), escaso y caro, así que el scheduler debe colocarlos con cuidado. Y los archivos de los modelos pesan gigabytes, así que se descargan una vez y se guardan en un volumen.

## Conceptos

- **Server-Sent Events (SSE)**: el servidor mantiene abierta una respuesta HTTP y va enviando líneas `data: {…}` conforme se generan los tokens, y termina con `data: [DONE]`. Ningún salto (Gateway, proxy, app) debe acumular la respuesta ni cortarla por timeout.
- **Timeouts en cada salto**: cliente → edge (`timeouts.request` del HTTPRoute) → app → proveedor del modelo. Gana el timeout *más corto*. Anótalos salto por salto.
- **Rollouts vs peticiones largas**: a un pod que se reemplaza hay que dejarlo terminar su stream más largo. Por eso el drain ≥ la petición más larga, y la gracia > preStop + drain.
- **Recursos extendidos**: los nodos anuncian dispositivos contables (`nvidia.com/gpu: 4`). Los pods los piden en `resources.limits`. Son números enteros, nunca se comparten y nunca se sobrecomprometen. Los anuncia un **device plugin** (o, más reciente, un driver de **DRA**).
- **Taints y tolerations**: un taint en un nodo repele a los pods ("nodos de GPU solo para trabajo de GPU"). Una toleration en un pod lo deja entrar. Combínala con un **nodeSelector** o afinidad para que el pod de GPU también *prefiera* o *exija* esos nodos: una toleration solo permite, no atrae.
- **DRA (Dynamic Resource Allocation)**: el modelo más nuevo, GA en Kubernetes 1.34+. Los pods piden un **ResourceClaim** ("una GPU con ≥ 40 GB de memoria") en vez de un simple número, y los drivers eligen y preparan un dispositivo que cumpla. Aquí solo como concepto: kind no tiene GPUs reales.

<a id="lab-51"></a>

## Lab 5.1: streaming y peticiones largas (2 h) ★ compuerta

Contra tu manifiesto corren dos experimentos. El primero es una llamada de 40 segundos a través del edge. El segundo, un stream de 25 segundos mientras `kubectl rollout restart` reemplaza todos los pods. Los dos fallan con el starter. Corrige el timeout de la ruta, la gracia, el drain y el preStop.

- **Predice:** con `timeouts.request: 10s`, ¿qué código recibe la petición de 40 s, y de quién: del gateway o de Traefik?
- Los headers del mock hacen el experimento repetible: `X-Mock-Latency-Ms: 40000` y `X-Mock-Stream-Delay-Ms: 1000`.

<a id="lab-52"></a>

## Lab 5.2: scheduling de aceleradores (1.5 h) ★

`course start 5.2` hace que el nodo finja tener una `example.com/gpu`, con la label y el taint que tendría un pool real de nodos con GPU. Tu pod `inference` está en Pending. Lee sus Events y corrige las tres causas. Después, el checker lanza un segundo pod con GPU, que debe quedarse en Pending con *Insufficient example.com/gpu*. Eso demuestra que tu pod realmente ocupa el dispositivo.

> `course reset 5.2` quita la GPU falsa y el taint, porque los otros labs necesitan un nodo sin taints.

<a id="lab-53"></a>

## Lab 5.3: un modelo local real (2 h, opcional)

Corre **Ollama** dentro del clúster como StatefulSet, con el directorio de modelos en un PersistentVolume. Un Job descarga `qwen2.5:0.5b` una sola vez. Después cambia el gateway a `provider: ollama`. El checker borra el pod de Ollama y espera que el modelo siga ahí, sin una segunda descarga.

- Necesita unos 2 GB de RAM libres. La primera respuesta en CPU tarda, porque el modelo tiene que cargarse.
- Esto es también lo que necesita el gateway del Curso 1 para el cambio en el proyecto final (ver CAPSTONE.md).

## Preguntas de repaso

1. Nombra los saltos que pueden cortar por timeout una petición de chat en streaming, del cliente al modelo.
2. ¿Por qué el drain debe durar al menos lo que el stream más largo?
3. ¿Qué hace una toleration, y qué *no* hace?
4. ¿Por qué las GPUs van en `resources.limits` y no en un esquema tipo CPU de "pide poco, usa más"?
5. ¿Qué agrega DRA comparado con `nvidia.com/gpu: 1`?
6. ¿Por qué poner los archivos del modelo en un PersistentVolume y no dentro de la imagen?

<details><summary>Respuestas</summary>

1. Cliente, Gateway/HTTPRoute del edge, cualquier proxy o balanceador, la app del gateway y la llamada al proveedor del modelo.
2. Si no, un rollout mata el pod viejo mientras un cliente todavía está recibiendo tokens.
3. Permite que un pod entre a nodos con taint. No lo atrae hacia ellos; para eso necesitas un nodeSelector o afinidad.
4. Los recursos extendidos son dispositivos completos que no se comparten ni se sobrecomprometen, así que el request debe ser igual al limit.
5. Peticiones por atributos (memoria, modelo, compartición), con drivers que asignan y preparan un dispositivo concreto, en vez de un simple conteo.
6. Pesan gigabytes. Meterlos en la imagen hace lentos todos los pulls y rollouts; un volumen los descarga una vez y los conserva entre reinicios.

</details>

**Lectura breve (en inglés):** [HTTPRoute timeouts](https://gateway-api.sigs.k8s.io/reference/api-types/httproute/#timeouts-optional) · [Taints and tolerations](https://kubernetes.io/docs/concepts/scheduling-eviction/taint-and-toleration/) · [DRA](https://kubernetes.io/docs/concepts/scheduling-eviction/dynamic-resource-allocation/)
