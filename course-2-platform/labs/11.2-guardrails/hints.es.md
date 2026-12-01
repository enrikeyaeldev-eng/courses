## Pista 1
`kubectl apply --dry-run=server -f ai-generated/` pasa los manifiestos por el control de admisión, guardrails incluidos, sin crear nada. Reporta la primera regla que falla en cada objeto. Corrígela y vuelve a ejecutarlo. El conjunto completo de reglas está en `platform/guardrails/policies.yaml`.

## Pista 2
Las correcciones, en orden: un tag de versión real; `resources` con request y límite de memoria; un `readinessProbe`; `securityContext.runAsNonRoot: true` en el pod; `allowPrivilegeEscalation: false` en el contenedor y sin `privileged`; sin `hostPath`; la API key en un `Secret` referenciado con `valueFrom.secretKeyRef`; y un Service ClusterIP (expónlo después con un HTTPRoute).

## Pista 3
El CEL de tu política: `object.spec.template.spec.containers.all(c, c.image.contains('@') || (c.image.split('/')[c.image.split('/').size() - 1].contains(':') && !c.image.endsWith(':latest')))`. Solo cuenta el último segmento de la ruta, porque `localhost:5001/...` ya contiene dos puntos (el puerto).
