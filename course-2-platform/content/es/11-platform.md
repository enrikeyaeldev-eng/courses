---
title: "11 · Ingeniería de plataforma"
module: M11
minutes: 180
---

# 11 · Ingeniería de plataforma: caminos dorados y guardrails

[English](../en/11-platform.md) · **Español**

## Calentamiento (una pregunta de cada uno de cuatro módulos)

1. ¿Qué función de Kustomize hace que un cambio de configuración reinicie los pods solo?
2. ¿Qué valida `spec:inputs`, y cuándo?
3. ¿Cuándo corre la `validation` de un módulo de Terraform?
4. ¿Qué ajuste del `securityContext` del pod hace que Kubernetes se niegue a correr el contenedor como root?

<details><summary>Respuestas</summary>

1. El sufijo hash del contenido en los ConfigMaps/Secrets generados.
2. Que los inputs estén presentes, sus tipos, regex y opciones, al incluir el archivo, antes de que corra cualquier job.
3. En el plan, cuando se evalúan los inputs del módulo.
4. `runAsNonRoot: true`.

</details>

## Por qué importa

Ya sabes Docker, Kubernetes, Helm, GitLab CI, Terraform y observabilidad. La mayoría de los desarrolladores de tus futuros equipos no los saben, y no deberían necesitarlos. La **ingeniería de plataforma** empaqueta ese conocimiento como un producto que usan otros equipos: un **camino dorado** (golden path: la forma fácil y soportada de publicar un servicio) más **guardrails** (reglas que frenan configuraciones peligrosas, las haya escrito quien sea, incluido un asistente de IA).

## Conceptos

- **Camino dorado (camino pavimentado)**: plantillas con opinión (un chart, una plantilla de CI, un módulo de Terraform) más un scaffold, para que un servicio nuevo nazca con forma de producción. Es *opcional* y atractivo, no obligatorio: los equipos lo siguen porque es lo más rápido.
- **La plataforma como producto**: sus usuarios son desarrolladores. Mide el tiempo hasta el primer despliegue, pide feedback y trata la confusión como un bug de la plataforma.
- **Guardrails vs compuertas**: los guardrails son automáticos, rápidos y se explican solos ("se requiere límite de memoria"). Úsalos donde una regla nunca deba romperse. Usa revisión humana para las decisiones de criterio.
- **ValidatingAdmissionPolicy (VAP)**: el motor de políticas integrado en Kubernetes (GA desde 1.30). Las reglas se escriben con expresiones **CEL** y las revisa el API server, así que aplican igual a `kubectl`, Helm, CI y Argo CD. Prueba cualquier manifiesto con `kubectl apply --dry-run=server`. (Kyverno y OPA Gatekeeper son alternativas populares con más funciones.)
- **Configuración generada por IA**: los asistentes escriben YAML creíble muy rápido y repiten malos hábitos comunes (`:latest`, contenedores privilegiados, secretos en env, balanceadores públicos). Pon las reglas en la plataforma, no en la memoria de quien revisa, para que apliquen a todos los autores.

```mermaid
flowchart LR
  dev[desarrollador o asistente de IA] -->|scaffold.sh| svc[services/hello\nDockerfile + main.tf]
  svc -->|plantilla de CI| img[(registry)]
  svc -->|módulo Terraform → chart| api[API server]
  api -->|ValidatingAdmissionPolicy| ok{¿permitido?}
  ok -- sí --> run[servicio corriendo\nPDB, probes, no root, ruta]
  ok -- no --> msg[mensaje de error claro]
```

<a id="lab-111"></a>

## Lab 11.1: el camino dorado (2 h) ★ compuerta

Durante una hora eres el equipo "hello", que sabe Docker y nada más. Usando solo `platform/golden-path/`, crea el servicio con el scaffold, constrúyelo y escanéalo en CI, despliégalo con el Terraform generado y escribe feedback para el equipo de plataforma. Cuenta tus comandos.

<a id="lab-112"></a>

## Lab 11.2: guardrails para configuración generada por IA (1 h) ★

Un asistente generó manifiestos para "el gateway con su API key, accesible desde afuera". Ejecuta `kubectl apply --dry-run=server -f ai-generated/` y corrige cada violación *conservando la intención* (la app sigue corriendo y sigue recibiendo su key). Después escribe tú un guardrail más: nada de `:latest` ni imágenes sin tag.

## Preguntas de repaso

1. ¿Qué diferencia a un camino dorado de un estándar obligatorio?
2. ¿Por qué aplicar reglas en el control de admisión y no solo en CI?
3. ¿Qué hace `kubectl apply --dry-run=server` que `--dry-run=client` no hace?
4. Nombra cuatro cosas que los guardrails suelen rechazar en manifiestos generados por IA.
5. ¿Por qué la regla de imágenes debe revisar el `:` solo en el último segmento de la ruta?

<details><summary>Respuestas</summary>

1. Es el camino soportado más fácil, y se elige porque ahorra tiempo; los equipos *pueden* salirse (y entonces se hacen cargo del trabajo extra).
2. Todos los caminos al clúster (kubectl, Helm, Argo CD, otros pipelines) pasan por el API server; las revisiones de CI cubren solo un camino.
3. Manda los objetos por el API server, incluidas las políticas de admisión, sin guardarlos.
4. Cuatro de estas: imágenes `:latest` o sin tag, sin resources, sin probes, contenedores privilegiados o con escalamiento de privilegios, correr como root, volúmenes hostPath, secretos literales en env, Services LoadBalancer/NodePort.
5. Porque el host del registry puede incluir un puerto (`localhost:5001/…`), que también lleva dos puntos.

</details>

**Lectura breve (en inglés):** [CNCF Platforms white paper](https://tag-app-delivery.cncf.io/whitepapers/platforms/) · [ValidatingAdmissionPolicy](https://kubernetes.io/docs/reference/access-authn-authz/validating-admission-policy/) · [CEL in Kubernetes](https://kubernetes.io/docs/reference/using-api/cel/)
